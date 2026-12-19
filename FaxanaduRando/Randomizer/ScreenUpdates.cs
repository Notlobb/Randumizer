#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

// "Update screens", the passes run after the screen randomization, on the finished screen links and sprite
// lists, over the screens as UpdatedScreens left them.
//
// The top and bottom, as the left and right edges, are filled only where no screen is linked there
// (and one was in the original game); an edge that is linked stays as it is. On the screens in FillAllEdges
// (the community screens, and those listed there) every edge with no screen linked is filled, whether or not
// one was linked in the original game.
//
// A ladder that runs off the top or bottom of a screen with no screen there has its one block at the
// edge filled with a solid block, so it no longer leads off the screen; the rest of the ladder stays.
// The edge block stays a ladder where the hero still needs it: where he can step off the ladder there
// (onto a ledge, a door, an item or another ladder, or his foot on the floor), or, going up, where his
// head is in it when he steps off the ladder a row below.
//
// Open space in the bottom row with no screen below becomes floor, where the hero still has his
// height of room above it and no sprite is there or just above it.
//
// At the left and right edges where no screen is linked, open space becomes wall where the block a
// column in is open, so the hero still gets past, and no sprite is in it. Only plain air or background
// is filled, never a ladder, door or area transition block.
//
// Everything filled is made of the world's fill block (FillBlocks); Eolis, which has none, uses a solid
// block from around each filled block.
//
// The old screen code's dummy link down from the screen right of Forepaw (to the Joker spring's screen,
// when the shuffle links it nowhere down) is removed; its ladder down is then filled.
//
// The screens are then written back with ScreenTilemaps.PatchTilemaps, which packs every world's screens
// again.

namespace FaxanaduRando.Randomizer
{
    internal static class ScreenUpdates
    {
        private const int Columns = ScreenTilemap.Width, Rows = ScreenTilemap.Height, Blocks = Rows * Columns;
        private const int Air = 0, Solid = 1, Ladder = 2, Door = 3, Background = 4;
        private static readonly int[] CopyOffsets = { 1, Columns, Columns + 1 };
        private static readonly string[] AreaNames = { "EOLIS", "TRUNK", "MIST", "TOWNS", "BUILDINGS", "BRANCH", "DARTMOOR", "ZENIS" };

        // the block every filled block is made of, per world (a solid block of that world; decimal, so 30 is $1E).
        // a world not listed fills with a solid block from around each filled block
        private static readonly Dictionary<int, byte> FillBlocks = new()
        {
            [ScreenTables.AreaTrunk] = 8,
            [ScreenTables.AreaMist] = 4,
            [ScreenTables.AreaBranch] = 38,
            [ScreenTables.AreaDartmoor] = 30,
            [ScreenTables.AreaEvilOnesLair] = 30,
        };

        // screens with every edge that leads nowhere filled, not only those that were linked in the original game
        // (FillsAllEdges): besides the community screens, which are all new, these
        private static readonly HashSet<(int Area, int Screen)> FillAllEdges = new()
        {
            // the final door room, which the screen shuffle links only once
            (ScreenTables.AreaEvilOnesLair, Zenis.FinalDoorRoom),
        };

        // whether every edge of a screen that leads nowhere is filled: the community screens (every screen past
        // the world's screens in the original game) and the screens in FillAllEdges
        public static bool FillsAllEdges(int area, int screen, int originalCount) =>
            screen >= originalCount || FillAllEdges.Contains((area, screen));

        // the screens being updated in this randomization (null when Update screens is off): the edited screens
        // are put in before the screen shuffle, which connects the lair by them, and written to the ROM after
        public static ScreenTilemaps? Tilemaps { get; set; }

        // a change to a screen
        public abstract record Change(int Area, int Screen);
        // a filled ladder: the column, and the edge it ran off
        public sealed record LadderFill(int Area, int Screen, int Column, bool Up) : Change(Area, Screen);
        // open space in the bottom row with nothing to fall on below, made floor: the column
        public sealed record FloorFill(int Area, int Screen, int Column) : Change(Area, Screen);
        // an enemy standing in the bottom row where it becomes floor, moved up a row onto it: the column
        public sealed record EnemyRaised(int Area, int Screen, int Column) : Change(Area, Screen);
        // open space at the left or right edge with nothing to walk on to, made wall: the rows
        public sealed record EdgeFill(int Area, int Screen, bool Left, List<int> Rows) : Change(Area, Screen);
        // the old screen code's dummy link down from a screen, removed
        public sealed record DummyLinkRemoved(int Area, int Screen, int To) : Change(Area, Screen);

        // fill the dead-end ladders, floors and edges in the screens whose links lead nowhere in content but
        // somewhere in the original ROM, and write every screen to the ROM. returns the spoiler lines
        public static List<string> Apply(byte[] content, byte[] originalContent, ScreenTilemaps tilemaps)
        {
            var prg = ScreenTables.Prg(content);
            var original = ScreenTables.Prg(originalContent);
            var originalTilemaps = new ScreenTilemaps(originalContent);
            var world = WorldSprites.Read(prg);
            var changes = new List<Change>();

            // the old screen code links the screen right of Forepaw down to the Joker spring's screen when the
            // shuffle links it nowhere down (that screen doesn't link back, and its ceiling stops the hero): no link
            int trunkScroll = DoorTables.Scroll(prg, ScreenTables.AreaTrunk);
            int down = trunkScroll + Trunk.ForePawRightScreen * 4 + 3;
            int jokerUp = trunkScroll + Trunk.JokerSpringScreen * 4 + 2;
            if (prg[down] == Trunk.JokerSpringScreen && prg[jokerUp] != Trunk.ForePawRightScreen)
            {
                prg[down] = 0xFF;
                changes.Add(new DummyLinkRemoved(ScreenTables.AreaTrunk, Trunk.ForePawRightScreen, Trunk.JokerSpringScreen));
            }

            // again until nothing more is filled: filling part of a group of ladders can leave the rest of it
            // leading nowhere (as wide ladders in the lair do)
            for (int area = 0; area < ScreenTables.AreaCount; area++)
            {
                for (int round = 0; round < 4; round++)
                {
                    var made = ApplyArea(prg, original, originalTilemaps[area].Count, world, area, tilemaps[area]);
                    changes.AddRange(made);
                    if (!made.Any(c => c is LadderFill or FloorFill or EdgeFill)) break;
                }
            }
            if (changes.OfType<EnemyRaised>().Any()) world.WriteTo(prg);
            ScreenTables.CopyBack(prg, content);

            tilemaps.PatchTilemaps(content);
            return Spoiler(changes).ToList();
        }

        // one line per area with filled ladders, one per area with filled floors, and so on, for the spoiler
        private static IEnumerable<string> Spoiler(IEnumerable<Change> changes) =>
            changes.OfType<LadderFill>().GroupBy(f => f.Area).Select(g => $"{AreaNames[g.Key]} LADDERS FILLED: " +
                    string.Join(", ", g.Select(f => $"SCREEN {f.Screen} {(f.Up ? "UP" : "DOWN")} AT {f.Column}")))
                .Concat(changes.OfType<FloorFill>().GroupBy(f => f.Area).Select(g => $"{AreaNames[g.Key]} FLOORS FILLED: " +
                    string.Join(", ", g.GroupBy(f => f.Screen).Select(s => $"SCREEN {s.Key} AT {string.Join(" ", s.Select(f => f.Column))}"))))
                .Concat(changes.OfType<EnemyRaised>().GroupBy(f => f.Area).Select(g => $"{AreaNames[g.Key]} ENEMIES RAISED ONTO FLOORS: " +
                    string.Join(", ", g.Select(f => $"SCREEN {f.Screen} AT {f.Column}"))))
                .Concat(changes.OfType<EdgeFill>().GroupBy(e => e.Area).Select(g => $"{AreaNames[g.Key]} EDGES FILLED: " +
                    string.Join(", ", g.Select(e => $"SCREEN {e.Screen} {(e.Left ? "LEFT" : "RIGHT")} ROWS {string.Join(" ", e.Rows)}"))))
                .Concat(changes.OfType<DummyLinkRemoved>().Select(d => $"{AreaNames[d.Area]} DUMMY LINK REMOVED: SCREEN {d.Screen} DOWN TO {d.To}"));

        private static byte[] ToBlocks(ScreenTilemap tilemap)
        {
            var blocks = new byte[Blocks];
            for (int i = 0; i < Blocks; i++) blocks[i] = tilemap[i % Columns, i / Columns];
            return blocks;
        }

        // the bits a screen packs into (the game's screen compression: a copy of the block to the left, above
        // or above left, or an 8-bit block)
        private static int EncodedBits(byte[] blocks)
        {
            int bits = 0;
            for (int i = 0; i < Blocks; i++)
                bits += Array.Exists(CopyOffsets, d => i - d >= 0 && blocks[i - d] == blocks[i]) ? 2 : 10;
            return bits;
        }

        private static List<Change> ApplyArea(byte[] prg, byte[] original, int originalCount, WorldSprites world, int area,
            List<ScreenTilemap> tilemaps)
        {
            int properties = DoorTables.Properties(prg, area), scroll = DoorTables.Scroll(prg, area);
            int originalScroll = DoorTables.Scroll(original, area);
            int Property(byte block) => prg[properties + block] & 0x0F;
            bool Impassable(byte block) => prg[ScreenTables.BlockPropertyImpassableMap + Property(block)] != 0;
            var screens = tilemaps.Select(ToBlocks).ToArray();
            int count = screens.Length;
            if (FillBlocks.TryGetValue(area, out byte areaFillBlock) && Property(areaFillBlock) != Solid)
                throw new InvalidOperationException($"{AreaNames[area]} fill block {areaFillBlock:X2} isn't solid");

            // the top (up) or bottom of a screen leads nowhere when no screen is linked that way, as at the left and
            // right; a screen linked there stays as it is. fillable when one was linked in the original game
            bool Dead(int s, bool up) => prg[scroll + s * 4 + (up ? 2 : 3)] >= count;
            bool Fillable(int s, int x, bool up) => Dead(s, up) &&
                (FillsAllEdges(area, s, originalCount) || original[originalScroll + s * 4 + (up ? 2 : 3)] < originalCount);
            // at the left or right edge only where no screen is linked there (a linked edge stays as it is), and one
            // was in the original game
            bool SideFillable(int s, bool left) => prg[scroll + s * 4 + (left ? 0 : 1)] == 0xFF &&
                (FillsAllEdges(area, s, originalCount) || original[originalScroll + s * 4 + (left ? 0 : 1)] != 0xFF);
            // open space to fill: plain air or background, not a ladder, door or area transition block
            bool Empty(byte block) => Property(block) is Air or Background;

            var all = new List<Change>();
            for (int s = 0; s < count; s++)
            {
                var changes = new List<Change>();
                var blocks = screens[s];
                var placements = world.Find(area, s)?.Sprites ?? new();
                var taken = placements.Select(p => (p.Location & 0x0F, p.Location >> 4)).ToHashSet();
                // items and people (not enemies), which the hero may need to reach from the ladder
                var sprites = placements.Where(p => !Sprite.enemies.Contains(p.Id)).Select(p => (p.Location & 0x0F, p.Location >> 4)).ToHashSet();
                var result = (byte[])blocks.Clone();
                int At(int x, int r) => blocks[r * Columns + x];
                bool Inside(int x, int r) => x is >= 0 and < Columns && r is >= 0 and < Rows;
                bool IsLadder(int x, int r) => Inside(x, r) && Property((byte)At(x, r)) == Ladder;
                bool Standable(int x, int r) => Inside(x, r) && r + 1 < Rows && !Impassable((byte)At(x, r)) && Impassable((byte)At(x, r + 1));
                // a place on a ladder (column x, the hero's feet in row r) where the hero can get off it: onto
                // a ledge or the floor, at a door or an item; or onto another ladder beside it
                bool Off(int x, int r) =>
                    Standable(x - 1, r) || Standable(x + 1, r) ||
                    (Inside(x - 1, r) && Property((byte)At(x - 1, r)) == Door) || (Inside(x + 1, r) && Property((byte)At(x + 1, r)) == Door) ||
                    sprites.Contains((x - 1, r)) || sprites.Contains((x, r)) || sprites.Contains((x + 1, r)) ||
                    (r + 1 < Rows && Impassable((byte)At(x, r + 1)));

                var cells = new HashSet<int>();

                // first the edge walls, at the left and right edges with no screen linked there: open space becomes
                // wall, where the block a column in is open (so the hero still gets past: a passage one block wide
                // along the edge stays) and no sprite is in it
                foreach (bool left in new[] { true, false })
                {
                    int edge = left ? 0 : Columns - 1, inner = left ? 1 : Columns - 2;
                    if (!SideFillable(s, left)) continue;
                    var rows = Enumerable.Range(0, Rows).Where(r => Empty((byte)At(edge, r)) &&
                        !Impassable((byte)At(inner, r)) && !taken.Contains((edge, r))).ToList();
                    if (rows.Count == 0) continue;
                    foreach (int r in rows) cells.Add(r * Columns + edge);
                    changes.Add(new EdgeFill(area, s, left, rows));
                }

                foreach (bool up in new[] { true, false })
                {
                    int edge = up ? 0 : Rows - 1, step = up ? 1 : -1;
                    var done = new HashSet<int>();
                    for (int x = 0; x < Columns; x++)
                    {
                        if (!IsLadder(x, edge) || done.Contains(edge * Columns + x) || !Fillable(s, x, up)) continue;
                        // the ladder blocks joined to this one (ladders that branch, or run sideways): with no
                        // way off any of them, they are all filled
                        var group = new HashSet<int> { edge * Columns + x };
                        var queue = new Queue<int>(group);
                        while (queue.Count > 0)
                        {
                            int c = queue.Dequeue(), cx = c % Columns, cr = c / Columns;
                            foreach (var (nx, nr) in new[] { (cx - 1, cr), (cx + 1, cr), (cx, cr - 1), (cx, cr + 1) })
                                if (IsLadder(nx, nr) && group.Add(nr * Columns + nx)) queue.Enqueue(nr * Columns + nx);
                        }
                        done.UnionWith(group);
                        var edgeColumns = group.Where(c => c / Columns == edge && Fillable(s, c % Columns, up)).Select(c => c % Columns).ToList();
                        // a way off: a place to get off, or an edge of the screen the ladders do lead on from
                        bool Leads(int c) => (c / Columns == 0 && !Dead(s, true)) || (c / Columns == Rows - 1 && !Dead(s, false));
                        // only the ladder's block at the edge is filled, never more of it
                        if (!group.Any(c => Off(c % Columns, c / Columns) || Leads(c)))
                        {
                            cells.UnionWith(edgeColumns.Select(c => edge * Columns + c));
                            changes.AddRange(edgeColumns.Select(c => new LadderFill(area, s, c, up)));
                            continue;
                        }
                        foreach (int column in edgeColumns)
                        {
                            // a ladder beside it that isn't a twin (another ladder off the same edge, which leads
                            // nowhere too, so is no way off)
                            bool Beside(int n, int r) => IsLadder(n, r) && !edgeColumns.Contains(n);
                            // the ladder's path from the edge in: along its column, and where its column ends, on
                            // along the one ladder joined to it at the side (as on the Tower of Fortress entrance,
                            // where the ladder up meets the ladder from the floor). where the path goes on and a
                            // ladder is beside it, that ladder is a way off
                            var path = new List<(int X, int R)>();
                            var branch = new List<bool>();
                            for (int px = column, pr = edge; IsLadder(px, pr) && !path.Contains((px, pr));)
                            {
                                path.Add((px, pr));
                                var sides = new[] { px - 1, px + 1 }.Where(n => Beside(n, pr) && !path.Contains((n, pr))).ToList();
                                if (IsLadder(px, pr + step)) { branch.Add(sides.Count > 0); pr += step; }
                                else if (sides.Count == 1) { branch.Add(false); px = sides[0]; }
                                else { branch.Add(sides.Count > 1); break; }
                            }
                            // the first way off from the edge
                            int exit = Enumerable.Range(0, path.Count).Where(i => Off(path[i].X, path[i].R) || branch[i] ||
                                Leads(path[i].R * Columns + path[i].X)).DefaultIfEmpty(-1).First();
                            // the path up to the way off is of no use. going up the hero's head is a row above their
                            // feet there, so that block stays; going down nothing is in the way. of that, only the
                            // edge block is filled (below)
                            var fill = exit < 0 ? path : path.Take(exit).Where(p => !up || p != (path[exit].X, path[exit].R - 1)).ToList();
                            // beside a twin that does lead on, the ladder is filled as far as the twin runs beside it:
                            // the twin is the way on
                            int alongside = new[] { column - 1, column + 1 }.Where(n => IsLadder(n, edge) && !Dead(s, up))
                                .Select(n => path.TakeWhile(p => p.X == column && IsLadder(n, p.R)).Count()).DefaultIfEmpty(0).Max();
                            fill = fill.Union(path.Take(alongside)).Where(p => p == (column, edge)).ToList();
                            if (fill.Count == 0) continue;
                            foreach (var (fx, fr) in fill) cells.Add(fr * Columns + fx);
                            changes.Add(new LadderFill(area, s, column, up));
                        }
                    }
                }

                // open space in the bottom row where the hero can't fall on becomes floor, where he still has his
                // height of room above it and no sprite is there or just above (nothing gets buried). an enemy
                // standing in the bottom row (a sprite's row is where its feet are: it stood on the screen below)
                // moves up a row onto the new floor, if no other sprite is there and its sprite list is this
                // screen's alone
                bool ownList = world.Find(area, s) is not { } list || list.Screens.Count == 1;
                var raised = new List<int>();
                for (int x = 0; x < Columns; x++)
                {
                    if (cells.Contains((Rows - 1) * Columns + x) || !Empty((byte)At(x, Rows - 1)) || !Fillable(s, x, false)) continue;
                    if (Impassable((byte)At(x, Rows - 2)) || Impassable((byte)At(x, Rows - 3))) continue;
                    if (taken.Contains((x, Rows - 2))) continue;
                    if (taken.Contains((x, Rows - 1)))
                    {
                        var standing = placements.Where(p => (p.Location & 0x0F, p.Location >> 4) == (x, Rows - 1)).ToList();
                        if (!ownList || standing.Count != 1 || !Sprite.enemies.Contains(standing[0].Id)) continue;
                        changes.Add(new EnemyRaised(area, s, x));
                        raised.Add(x);
                    }
                    cells.Add((Rows - 1) * Columns + x);
                    changes.Add(new FloorFill(area, s, x));
                }

                // each filled block is the world's fill block; in a world without one, a plain solid block from
                // around it, the one that packs smallest, else the one that looks best: two over in the row first,
                // for checkered walls
                var common = blocks.Where(b => Property(b) == Solid).GroupBy(b => b).OrderByDescending(g => g.Count()).Select(g => g.Key);
                foreach (int cell in cells.OrderBy(c => c))
                {
                    if (FillBlocks.TryGetValue(area, out byte fillBlock))
                    {
                        result[cell] = fillBlock;
                        continue;
                    }

                    int x = cell % Columns, r = cell / Columns;
                    var candidates = new[] { (x - 2, r), (x + 2, r), (x - 1, r), (x + 1, r), (x, r - 1), (x - 1, r - 1), (x + 1, r - 1), (x, r + 1) }
                        .Where(c => Inside(c.Item1, c.Item2)).Select(c => result[c.Item2 * Columns + c.Item1])
                        .Where(b => Property(b) == Solid).Concat(common.Take(1)).Distinct().ToList();
                    if (candidates.Count == 0) { changes.Clear(); raised.Clear(); break; }
                    result[cell] = candidates.MinBy(b => { result[cell] = b; return EncodedBits(result); });
                }
                if (changes.Count == 0) continue;

                for (int i = 0; i < Blocks; i++) tilemaps[s][i % Columns, i / Columns] = result[i];
                foreach (int x in raised)
                    foreach (var enemy in placements.Where(p => p.Location == (byte)(((Rows - 1) << 4) | x)))
                        enemy.SetY(Rows - 2);
                all.AddRange(changes);
            }
            return all;
        }
    }
}
