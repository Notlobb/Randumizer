#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

// "Community screens": new screens made by the community, stored in Resources\CommunityScreens.txt, added to the screen
// shuffle's pool. Each one is a screen in Echoes of Eolis tilemap format with its world as a number on the header
// line (EOE-TILEMAP world=1 screen=0 w=16 h=13; 0 Eolis, 1 Trunk, 2 Mist, 5 Branch, 6 Dartmoor, 7 Zenis; the
// screen number isn't used, as the screens are new), its 13 rows of 16 hex tiles, then one line per sprite (id x y,
// and its script if it has one, in hex) and, last, an optional line with the screen's event handler.
//
// A world's community screens are added only when the screen shuffle connects that world anew. They become new
// screens at the end of the world, with tilemaps, sprite lists and links of their own (the world's table of links
// moves to free space in bank 3, with room for them), and join the shuffle's candidates: a screen the shuffle
// doesn't place stays out of reach. Their edges are worked out from their tiles (ScreenReach): the ones the hero
// can walk, climb and jump between.
//
// Items on a community screen the shuffle places join the item shuffle with the rest of its world's items (it
// collects them from the screens the shuffle connected). A screen it doesn't place loses its items
// (RemoveUnplacedItems), so none is put out of reach. Only the game's own item sprites can be used: the IDs the
// Mixed item shuffle gives to keys, rings and equipment are other sprites in the game.

namespace FaxanaduRando.Randomizer
{
    internal static class CommunityScreens
    {
        public sealed record Community(int Area, int Line, ScreenTilemap Tilemap, List<Sprite> Sprites, byte? EventHandler);

        // the free space in bank 3 the moved tables of links go in: after the last area table (the lair's door
        // destinations end at $A23E), up to the Eolis door positions DoorRandomizer moves to $BF00
        public const int Bank = 3;
        public const int FreeSpaceStart = 0xA240, FreeSpaceEnd = 0xBF00;

        private static readonly string[] AreaNames = { "EOLIS", "TRUNK", "MIST", "TOWNS", "BUILDINGS", "BRANCH", "DARTMOOR", "ZENIS" };

        private static List<Community>? all;

        // every community screen in the data
        public static IReadOnlyList<Community> All => all ??= Parse(ReadResource());

        private static string ReadResource()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("CommunityScreens.txt")
                ?? throw new InvalidOperationException("The CommunityScreens.txt resource is missing");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        // the screens in the text: an EOE-TILEMAP line with the world, the tilemap's rows, then the sprite lines and
        // the event handler line, up to the next EOE-TILEMAP line
        public static List<Community> Parse(string text)
        {
            var result = new List<Community>();
            var header = new Regex(@"^EOE-TILEMAP\b.*\bworld=(\d+)", RegexOptions.IgnoreCase);
            int? area = null;
            int line = 0, headerLine = 0;
            var rows = new List<string>();
            var extra = new List<(int Line, string Text)>();

            FormatException Error(int at, string message) => new($"Community screens, line {at}: {message}");

            void Flush()
            {
                if (area is not { } a) return;
                if (a >= ScreenTables.AreaCount)
                    throw Error(headerLine, $"there is no world {a}");
                if (a is ScreenTables.AreaTowns or ScreenTables.AreaBuildings)
                    throw Error(headerLine, $"{AreaNames[a]} (world {a}) screens aren't shuffled, so it can't have community screens");
                if (rows.Count < ScreenTilemap.Height)
                    throw Error(headerLine, $"the screen has {rows.Count} rows, not {ScreenTilemap.Height}");

                var tilemap = new ScreenTilemap(string.Join("\n", rows));
                var sprites = new List<Sprite>();
                byte? eventHandler = null;
                for (int i = 0; i < extra.Count; i++)
                {
                    var (at, entry) = extra[i];
                    var values = entry.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => byte.TryParse(t, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b) ? (byte?)b : null).ToArray();
                    if (values.Any(v => v == null))
                        throw Error(at, $"\"{entry}\" isn't hex values");
                    if (values.Length == 1 && i == extra.Count - 1)
                    {
                        eventHandler = values[0];
                    }
                    else if (values.Length is 3 or 4)
                    {
                        var id = (Sprite.SpriteId)values[0]!.Value;
                        byte x = values[1]!.Value, y = values[2]!.Value;
                        if (x >= ScreenTilemap.Width || y >= ScreenTilemap.Height)
                            throw Error(at, $"the sprite at {x:X2} {y:X2} is outside the screen");
                        if (Sprite.itemIds.Contains(id) && !Sprite.vanillaItemIds.Contains(id))
                            throw Error(at, $"sprite {values[0]:X2} is only an item when the item shuffle makes it one (a key, ring or " +
                                "piece of equipment); use one of the game's own item sprites");
                        sprites.Add(Sprite.FromCoords(id, x, y, values.Length == 4 ? values[3] : null));
                    }
                    else
                    {
                        throw Error(at, $"\"{entry}\" isn't a sprite (id x y, and a script) or, on the last line, an event handler");
                    }
                }

                result.Add(new Community(a, headerLine, tilemap, sprites, eventHandler));
            }

            foreach (string raw in text.Split('\n'))
            {
                line++;
                string trimmed = raw.Trim();
                var match = header.Match(trimmed);
                if (match.Success)
                {
                    Flush();
                    area = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                    headerLine = line;
                    rows.Clear();
                    extra.Clear();
                }
                else if (area != null && trimmed.Length > 0)
                {
                    if (rows.Count < ScreenTilemap.Height) rows.Add(trimmed);
                    else extra.Add((line, trimmed));
                }
            }

            Flush();
            return result;
        }

        // add the community screens of the worlds the screen shuffle connects anew to their levels and tilemaps,
        // before the shuffle: new screens at the end of each world, among its candidates
        public static void Add(byte[] content, IEnumerable<Level> levels, ScreenTilemaps tilemaps, BankAddressAllocator alloc)
        {
            var prg = ScreenTables.Prg(content);
            foreach (var level in levels)
            {
                int area = (int)Door.OtherWorldDict[level.Number];
                var screens = All.Where(c => c.Area == area).ToList();
                if (screens.Count == 0 || !level.ShouldRandomizeScreens())
                {
                    continue;
                }

                int count = level.Screens.Count;
                if (tilemaps[area].Count != count)
                    throw new InvalidOperationException($"{AreaNames[area]} has {tilemaps[area].Count} tilemaps but {count} sprite lists");
                if (count + screens.Count > 0xFF)
                    throw new InvalidOperationException($"{AreaNames[area]} would have more than 255 screens");

                // the world's table of links (4 bytes per screen: left, right, up, down) moves to bank 3's free space,
                // with room for the new screens, which start linked nowhere. the area table points to it there
                int size = (count + screens.Count) * 4;
                int address = alloc.GetAddress(Bank);
                alloc.SetAddress(Bank, address + size);
                int table = Section.GetOffset(Bank, address, 0x8000);
                for (int s = 0; s < count; s++)
                {
                    var links = level.Screens[s].ScrollData;
                    content[table + s * 4] = links.Left;
                    content[table + s * 4 + 1] = links.Right;
                    content[table + s * 4 + 2] = links.Up;
                    content[table + s * 4 + 3] = links.Down;
                }
                for (int i = count * 4; i < size; i++)
                {
                    content[table + i] = 0xFF;
                }
                int header = ScreenTables.HeaderSize + DoorTables.TableOffset(prg, area);
                content[header + 4] = (byte)((address - 0x8000) & 0xFF);
                content[header + 5] = (byte)((address - 0x8000) >> 8);

                foreach (var community in screens)
                {
                    // the sprites are copied: the enemy shuffle changes them
                    var spriteSet = new SpriteSetCollection.SpriteSet { EventHandler = community.EventHandler };
                    spriteSet.Sprites.AddRange(community.Sprites.Select(s => new Sprite(s.Id, s.Location, s.Script)));
                    level.SpriteSets.Sets.Add(spriteSet);

                    var screen = new Screen((byte)level.Screens.Count, level.Number) { Sprites = spriteSet.Sprites };
                    ScreenReach.Connected(ScreenText.Rows(community.Tilemap, prg, area)).ApplyTo(screen);
                    level.Screens.Add(screen);
                    level.CommunityScreens.Add(screen);
                    // a copy: the passes after the screen shuffle change the tiles in place
                    tilemaps[area].Add(UpdatedScreens.Copy(community.Tilemap));
                }

                // every screen's links read again, from the moved table
                level.GetScrollingData(content);
            }
        }

        // after the screen shuffle: the items on the community screens it didn't place are removed, so the item
        // shuffle doesn't put any of its items out of reach there
        public static void RemoveUnplacedItems(IEnumerable<Level> levels)
        {
            foreach (var screen in levels.SelectMany(l => l.CommunityScreens).Where(s => !Placed(s)))
            {
                screen.Sprites.RemoveAll(s => Sprite.itemIds.Contains(s.Id));
            }
        }

        // a line per world with community screens, for the spoiler: each screen, and whether the shuffle placed it
        public static List<string> Spoiler(IEnumerable<Level> levels) =>
            levels.Where(l => l.CommunityScreens.Count > 0).Select(l => $"{AreaNames[(int)Door.OtherWorldDict[l.Number]]} COMMUNITY SCREENS: " +
                string.Join(", ", l.CommunityScreens.Select(s => $"{s.Number} {(Placed(s) ? "PLACED" : "NOT PLACED")}"))).ToList();

        private static bool Placed(Screen screen) =>
            screen.ScrollData.Left != 0xFF || screen.ScrollData.Right != 0xFF || screen.ScrollData.Up != 0xFF || screen.ScrollData.Down != 0xFF;
    }
}
