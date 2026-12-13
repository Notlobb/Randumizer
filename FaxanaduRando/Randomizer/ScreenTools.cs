#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

// Tools for reading and changing the game's screens.
// Everything here works on a PRG image: the ROM without its 16-byte iNES header,
// so PRG offset = bank * 0x4000 + (address - bank base).

namespace FaxanaduRando.Randomizer
{
    // PRG offsets of the game tables the screen tools read
    internal static class ScreenTables
    {
        public const int BankSize = 0x4000;
        public const int HeaderSize = 16;

        // bank 15, $DF34: the PRG bank of each area's screen data
        public const int AreaToScreenDataBanks = 0x3DF34;
        // bank 15, $DF3C: each area's index into the area table of its bank
        public const int AreaToBankOffset = 0x3DF3C;
        // bank 15, $E8D9: for each block property, whether the hero can't pass it
        public const int BlockPropertyImpassableMap = 0x3E8D9;
        // bank 11, $8210: each area's table of sprite list pointers
        public const int AreaSpriteAddresses = 0x2C210;

        public const int AreaCount = 8;
        public const int AreaEolis = 0, AreaTrunk = 1, AreaMist = 2, AreaTowns = 3, AreaBuildings = 4,
            AreaBranch = 5, AreaDartmoor = 6, AreaEvilOnesLair = 7;

        public static int Word(byte[] prg, int offset) => prg[offset] | (prg[offset + 1] << 8);

        // the PRG image of a ROM (without its header), and back
        public static byte[] Prg(byte[] content) => content.AsSpan(HeaderSize).ToArray();
        public static void CopyBack(byte[] prg, byte[] content) => Array.Copy(prg, 0, content, HeaderSize, prg.Length);
    }

    internal static class ScreenText
    {
        private const int Ladder = 2;

        // a screen as ScreenReach reads it: '#' impassable, '+' ladder, '.' the rest
        public static string[] Rows(ScreenTilemap tilemap, byte[] prg, int area)
        {
            int props = DoorTables.Properties(prg, area);
            return Enumerable.Range(0, ScreenTilemap.Height).Select(r => new string(Enumerable.Range(0, ScreenTilemap.Width).Select(x =>
            {
                int property = prg[props + tilemap[x, r]] & 0x0F;
                return property == Ladder ? '+' : prg[ScreenTables.BlockPropertyImpassableMap + property] != 0 ? '#' : '.';
            }).ToArray())).ToArray();
        }

        // the door on a screen, if it has one: its column and top row
        public static (int X, int Row)? Door(byte[] prg, int area, int screen)
        {
            for (int d = 0; prg[DoorTables.LocationOffset(prg, area, d)] != 0xFF; d++)
            {
                int at = DoorTables.LocationOffset(prg, area, d);
                if (prg[at] == screen) return (prg[at + 1] & 0x0F, prg[at + 1] >> 4);
            }
            return null;
        }
    }

    // the areas' door tables (bank 3): the screens with doors, and the block properties and links
    internal static class DoorTables
    {
        private const int Bank3 = 3 * ScreenTables.BankSize;

        // the PRG offset of an area's table header
        public static int TableOffset(byte[] prg, int area) =>
            Bank3 + ScreenTables.Word(prg, Bank3 + ScreenTables.Word(prg, Bank3) + area * 2);

        public static int LocationOffset(byte[] prg, int area, int door) =>
            Bank3 + ScreenTables.Word(prg, TableOffset(prg, area) + 6) + door * 4;

        // the area's block properties (one byte per block)
        public static int Properties(byte[] prg, int area) =>
            Bank3 + ScreenTables.Word(prg, TableOffset(prg, area) + 2);

        // the area's screen links (4 bytes per screen: left, right, up, down)
        public static int Scroll(byte[] prg, int area) =>
            Bank3 + ScreenTables.Word(prg, TableOffset(prg, area) + 4);
    }

    // one sprite placement in a screen's sprite list: entity and block position ($YX)
    internal sealed class SpritePlacement
    {
        public SpritePlacement(int offset, Sprite.SpriteId id, byte location)
        {
            Offset = offset;
            Id = id;
            Location = location;
        }

        // PRG offset of the entity byte; the position byte follows
        public int Offset { get; }
        public Sprite.SpriteId Id { get; set; }
        public byte Location { get; set; }

        public void SetY(int y) => Location = (byte)((Location & 0x0F) | ((y & 0x0F) << 4));
    }

    // a sprite list, and the screens that use it
    internal sealed class ScreenSprites
    {
        public ScreenSprites(int area, int offset) { Area = area; Offset = offset; }

        public int Area { get; }
        public int Offset { get; }
        public List<int> Screens { get; } = new();
        public List<SpritePlacement> Sprites { get; } = new();
    }

    // every screen's sprite list, read through the game's own tables: AREA_SPRITE_ADDRESSES (bank 11)
    // points at each area's per-screen list of pointers. sprite lists shared by several screens appear once
    internal sealed class WorldSprites
    {
        private const int SpriteBank = 11;

        public List<ScreenSprites> Lists { get; } = new();

        public static WorldSprites Read(byte[] prg)
        {
            var world = new WorldSprites();
            var byOffset = new Dictionary<int, ScreenSprites>();
            for (int area = 0; area < ScreenTables.AreaCount; area++)
            {
                int screenTable = Offset(SpriteBank, ScreenTables.Word(prg, ScreenTables.AreaSpriteAddresses + area * 2));
                // the pointer table sits right before the lists it points to, so it ends where the lowest list starts
                int lowest = int.MaxValue;
                for (int screen = 0; screenTable + screen * 2 < lowest; screen++)
                {
                    int listOffset = Offset(SpriteBank, ScreenTables.Word(prg, screenTable + screen * 2));
                    lowest = Math.Min(lowest, listOffset);
                    if (!byOffset.TryGetValue(listOffset, out var list))
                    {
                        list = new ScreenSprites(area, listOffset);
                        for (int o = listOffset; prg[o] != 0xFF; o += 2)
                            list.Sprites.Add(new SpritePlacement(o, (Sprite.SpriteId)prg[o], prg[o + 1]));
                        byOffset[listOffset] = list;
                        world.Lists.Add(list);
                    }
                    list.Screens.Add(screen);
                }
            }
            return world;
        }

        public ScreenSprites? Find(int area, int screen) => Lists.FirstOrDefault(l => l.Area == area && l.Screens.Contains(screen));

        // write every sprite placement back into the PRG image
        public void WriteTo(byte[] prg)
        {
            foreach (var list in Lists)
                foreach (var sprite in list.Sprites)
                {
                    prg[sprite.Offset] = (byte)sprite.Id;
                    prg[sprite.Offset + 1] = sprite.Location;
                }
        }

        // PRG offset of a CPU address ($8000-$BFFF) in a bank
        private static int Offset(int bank, int cpuAddr) => bank * ScreenTables.BankSize + (cpuAddr & 0x3FFF);
    }

    // a screen's edges for the screen randomization, worked out from its drawing: up and down where a
    // ladder meets the top or bottom row (by column); left and right by row, the rows the hero can walk
    // or jump through at that edge: for each place to stand there (open with ground below), the open rows
    // from that one up to three above
    internal sealed record Edges(int[] Up, int[] Down, int[] Left, int[] Right)
    {
        public static Edges Of(string[] rows)
        {
            int height = rows.Length, width = rows[0].Length;
            bool open(int x, int r) => rows[r][x] != '#';
            int[] side(int x)
            {
                var result = new SortedSet<int>();
                for (int f = 0; f + 1 < height; f++)
                    if (open(x, f) && !open(x, f + 1))
                        for (int r = f; r >= Math.Max(0, f - 3) && open(x, r); r--) result.Add(r);
                return result.ToArray();
            }
            int[] ladders(int r) => Enumerable.Range(0, width).Where(x => rows[r][x] == '+').ToArray();
            return new Edges(ladders(0), ladders(height - 1), side(0), side(width - 1));
        }

        // give a screen of the screen randomization these edges
        public void ApplyTo(Screen screen)
        {
            void set(Direction direction, int[] tiles, HashSet<byte> into)
            {
                into.Clear();
                screen.Directions.Remove(direction);
                if (tiles.Length == 0) return;
                screen.Directions.Add(direction);
                foreach (int t in tiles) into.Add((byte)t);
            }
            set(Direction.Up, Up, screen.OpenTilesUp);
            set(Direction.Down, Down, screen.OpenTilesDown);
            set(Direction.Left, Left, screen.OpenTilesLeft);
            set(Direction.Right, Right, screen.OpenTilesRight);
        }
    }

    // whether a screen drawn as text ('#' impassable, '+' ladder, '.' the rest) can be crossed: from every
    // way in, every way out can be reached. a model of the hero, from the game's movement: two blocks tall;
    // walks, falls and jumps (rising up to two rows, drifting up to three blocks either way at any height of
    // the jump); grabs a ladder he overlaps and hangs on it (he doesn't fall through one), climbs it no
    // higher than its top block and steps off it sideways, but can't jump from it.
    //
    // the ways in and out are the screen's Edges: each pair of rows on the left or right a neighbour could
    // share (the screen randomization fits neighbours by two shared rows), and each ladder at the top or
    // bottom row
    internal static class ScreenReach
    {
        private const int Width = 16, Height = 13;
        private const int Standing = 0, OnLadder = 1, OffBottom = 2;
        private const string Place = "THE DOOR";

        // what can't be reached, from where (none if the screen can be crossed every way)
        public static IReadOnlyList<string> Problems(string[] rows)
        {
            var (_, exits, explored) = Explore(rows);
            var problems = new List<string>();
            foreach (var (name, reached, offBottom, startsOff) in explored)
            {
                if (startsOff) { problems.Add($"FROM {name}: FALLS OFF THE BOTTOM"); continue; }
                var missing = exits.Where(e => !reached.Contains(e)).ToList();
                if (missing.Count > 0) problems.Add($"FROM {name}: CAN'T REACH {string.Join(", ", missing)}");
                if (offBottom) problems.Add($"FROM {name}: CAN FALL OFF THE BOTTOM");
            }
            return problems.Distinct().ToList();
        }

        // the screen's edges the hero can walk, climb and jump between, all of them both ways: its edges as
        // parts (each ladder at the top or bottom, and each run of edge rows on the left or right with two rows
        // next to each other, as neighbours share), keeping the largest set of parts that each reach every other.
        // with a place (a door: its column and top row), the set must hold the place too, both ways
        public static Edges Connected(string[] rows, (int X, int Row)? place = null)
        {
            var (edges, _, explored) = Explore(rows, place);
            var parts = new List<(char Side, int[] Tiles, string[] Ins, string[] Outs)>();
            foreach (var (side, tiles) in new[] { ('L', edges.Left), ('R', edges.Right) })
            {
                string name = side == 'L' ? "LEFT" : "RIGHT";
                for (int i = 0; i < tiles.Length;)
                {
                    int j = i;
                    while (j + 1 < tiles.Length && tiles[j + 1] == tiles[j] + 1) j++;
                    var run = tiles[i..(j + 1)];
                    if (run.Length >= 2)
                        parts.Add((side, run, run.Select(r => $"{name} ROW {r}").ToArray(), run.Skip(1).Select(r => $"{name} ROW {r}").ToArray()));
                    i = j + 1;
                }
            }
            foreach (int c in edges.Up) parts.Add(('U', new[] { c }, new[] { $"UP AT {c}" }, new[] { $"UP AT {c}" }));
            foreach (int c in edges.Down) parts.Add(('D', new[] { c }, new[] { $"DOWN AT {c}" }, new[] { $"DOWN AT {c}" }));
            if (place != null) parts.Add(('P', Array.Empty<int>(), new[] { Place }, new[] { Place }));

            var from = explored.GroupBy(e => e.Name).ToDictionary(g => g.Key, g => g.ToList());
            bool Reaches(int a, int b) => parts[a].Ins.All(i => !from.TryGetValue(i, out var list) ||
                list.All(e => !e.StartsOff && parts[b].Outs.All(e.Reached.Contains))) && parts[a].Ins.Any(from.ContainsKey);
            // the largest set of parts that all reach each other (a part reaching itself: every way in to every way out)
            var best = new List<int>();
            var placed = new HashSet<int>();
            for (int a = 0; a < parts.Count; a++)
            {
                if (placed.Contains(a) || !Reaches(a, a)) continue;
                if (place != null && a != parts.Count - 1 && !(Reaches(a, parts.Count - 1) && Reaches(parts.Count - 1, a))) continue;
                var group = Enumerable.Range(0, parts.Count).Where(b => Reaches(b, b) && Reaches(a, b) && Reaches(b, a)).ToList();
                placed.UnionWith(group);
                if (group.Count > best.Count || (group.Count == best.Count && group.Select(g => parts[g].Side).Distinct().Count() >
                        best.Select(g => parts[g].Side).Distinct().Count()))
                    best = group;
            }
            int[] Of(char side) => best.Where(g => parts[g].Side == side).SelectMany(g => parts[g].Tiles).Order().ToArray();
            return new Edges(Of('U'), Of('D'), Of('L'), Of('R'));
        }

        // places to stand (column, row of the feet) that the hero can get to from the edges Connected keeps
        // (or the door), but can't get back out of to all of them: pits and ledges he would be stuck in
        public static IReadOnlyList<(int X, int F)> Traps(string[] rows, (int X, int Row)? place = null)
        {
            var kept = Connected(rows, place);
            var stands = new List<(int, int)>();
            for (int x = 0; x < Width; x++)
                for (int f = 1; f + 1 < Height; f++)
                    if (rows[f][x] != '#' && rows[f - 1][x] != '#' && rows[f + 1][x] == '#') stands.Add((x, f));
            var (_, exits, explored) = Explore(rows, place, stands);
            var outs = exits.Where(e => Of(kept, e)).ToList();
            if (place != null) outs.Add(Place);
            var ins = explored.Where(e => !e.Name.StartsWith("AT ") && (e.Name == Place || Of(kept, e.Name)) && !e.StartsOff).ToList();
            return stands.Where(p => ins.Any(e => e.Reached.Contains($"AT {p.Item1},{p.Item2}")) &&
                explored.First(e => e.Name == $"AT {p.Item1},{p.Item2}") is var from && !outs.All(from.Reached.Contains)).ToList();
        }

        // whether a way in or out (by name) is one of the edges
        private static bool Of(Edges edges, string name)
        {
            var parts = name.Split(' ');
            int n = int.Parse(parts[^1]);
            return parts[0] switch
            {
                "LEFT" => edges.Left.Contains(n),
                "RIGHT" => edges.Right.Contains(n),
                "UP" => edges.Up.Contains(n),
                "DOWN" => edges.Down.Contains(n),
                _ => false
            };
        }

        // the screen's edges, its ways out, and from each way in: what it reaches, and whether it falls off the bottom
        private static (Edges Edges, List<string> Exits, List<(string Name, HashSet<string> Reached, bool OffBottom, bool StartsOff)> Explored)
            Explore(string[] rows, (int X, int Row)? place = null, List<(int X, int F)>? probes = null)
        {
            bool open(int x, int r) => x is >= 0 and < Width && (r < 0 || (r < Height && rows[r][x] != '#'));
            bool solid(int x, int r) => x is >= 0 and < Width && r is >= 0 and < Height && rows[r][x] == '#';
            bool ladder(int x, int r) => x is >= 0 and < Width && r is >= 0 and < Height && rows[r][x] == '+';
            // the hero with his feet in row f (his head in the row above)
            bool fits(int x, int f) => f < Height && open(x, f) && open(x, f - 1);
            bool onLadder(int x, int f) => ladder(x, f) || ladder(x, f - 1);

            // where a fall from (x, f) ends: on the ground, on a ladder (the hero hangs on it), or off the bottom
            IEnumerable<(int X, int F, int Kind)> fall(int x, int f)
            {
                for (; fits(x, f); f++)
                {
                    if (onLadder(x, f)) { yield return (x, f, OnLadder); yield break; }
                    if (solid(x, f + 1)) { yield return (x, f, Standing); yield break; }
                    if (f + 1 >= Height) { yield return (x, f, OffBottom); yield break; }
                }
            }

            // the places a move from a place leads to; air collects the places passed through in jumps
            IEnumerable<(int X, int F, int Kind)> moves((int X, int F, int Kind) at, List<(int X, int F)> air)
            {
                var (x, f, kind) = at;
                if (kind == OnLadder)
                {
                    for (int g = f - 1; fits(x, g) && onLadder(x, g); g--) yield return (x, g, OnLadder);
                    for (int g = f + 1; fits(x, g) && onLadder(x, g); g++) yield return (x, g, OnLadder);
                    foreach (var end in fall(x, f + 1)) yield return end;
                }
                // a step sideways; and (not from a ladder) a jump: rise 1 or 2, then drift up to 3 either way
                for (int rise = 0; rise <= (kind == OnLadder ? 0 : 2); rise++)
                {
                    int h = f - rise;
                    if (rise > 0)
                    {
                        if (!fits(x, h)) break;
                        air.Add((x, h));
                        if (onLadder(x, h)) yield return (x, h, OnLadder);
                    }
                    foreach (int dir in new[] { -1, 1 })
                        for (int step = 1; step <= (rise == 0 ? 1 : 3); step++)
                        {
                            int nx = x + dir * step;
                            if (!fits(nx, h)) break;
                            air.Add((nx, h));
                            if (onLadder(nx, h)) yield return (nx, h, OnLadder);
                            foreach (var end in fall(nx, h)) yield return end;
                        }
                }
            }

            var edges = Edges.Of(rows);
            var explored = new List<(string, HashSet<string>, bool, bool)>();
            // ways in: at each edge row (falling from there), or on a ladder at the top or bottom
            var entries = new List<(string Name, (int X, int F, int Kind) At)>();
            foreach (int r in edges.Left) if (fits(0, r)) foreach (var end in fall(0, r)) entries.Add(($"LEFT ROW {r}", end));
            foreach (int r in edges.Right) if (fits(Width - 1, r)) foreach (var end in fall(Width - 1, r)) entries.Add(($"RIGHT ROW {r}", end));
            foreach (int c in edges.Up) entries.Add(($"UP AT {c}", (c, 1, OnLadder)));
            foreach (int c in edges.Down) entries.Add(($"DOWN AT {c}", (c, Height - 1, OnLadder)));
            // a door (two blocks tall, its top block given): where the hero stands at it, a way in and a way out
            (int X, int F, int Kind)? door = place is { } p ? fall(p.X, p.Row + 1).Select(e => ((int, int, int)?)e).FirstOrDefault() : null;
            if (door != null) entries.Add((Place, door.Value));
            foreach (var (px, pf) in probes ?? new List<(int X, int F)>()) entries.Add(($"AT {px},{pf}", (px, pf, Standing)));
            // ways out: a pair of edge rows (named by its lower row, where the hero's feet are), or a ladder
            var exits = edges.Left.Where(r => edges.Left.Contains(r - 1)).Select(r => $"LEFT ROW {r}")
                .Concat(edges.Right.Where(r => edges.Right.Contains(r - 1)).Select(r => $"RIGHT ROW {r}"))
                .Concat(edges.Up.Select(c => $"UP AT {c}")).Concat(edges.Down.Select(c => $"DOWN AT {c}")).ToList();

            foreach (var (name, start) in entries)
            {
                if (start.Kind == OffBottom) { explored.Add((name, new HashSet<string>(), true, true)); continue; }
                var seen = new HashSet<(int, int, int)> { start };
                var queue = new Queue<(int X, int F, int Kind)>(seen);
                var air = new List<(int X, int F)>();
                bool offBottom = false;
                while (queue.Count > 0)
                    foreach (var next in moves(queue.Dequeue(), air))
                    {
                        if (next.Kind == OffBottom) offBottom = true;
                        else if (seen.Add(next)) queue.Enqueue(next);
                    }
                var reached = new HashSet<string>();
                foreach (var (x, f) in seen.Select(s => (s.Item1, s.Item2)).Concat(air))
                {
                    if (x == 0) reached.Add($"LEFT ROW {f}");
                    if (x == Width - 1) reached.Add($"RIGHT ROW {f}");
                }
                foreach (int c in edges.Up) if (seen.Contains((c, 0, OnLadder)) || seen.Contains((c, 1, OnLadder))) reached.Add($"UP AT {c}");
                foreach (int c in edges.Down) if (seen.Any(s => s.Item1 == c && s.Item2 >= Height - 1 && s.Item3 == OnLadder)) reached.Add($"DOWN AT {c}");
                if (door != null && seen.Contains(door.Value)) reached.Add(Place);
                foreach (var (px, pf) in probes ?? new List<(int X, int F)>()) if (seen.Contains((px, pf, Standing))) reached.Add($"AT {px},{pf}");
                explored.Add((name, reached, offBottom, false));
            }
            return (edges, exits, explored);
        }
    }
}
