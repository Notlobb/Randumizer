#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

// "Update screens": the edited screens, from Resources\UpdatedScreens.txt. Each one is a world name and a
// screen number on a line of its own, followed by the whole screen in Echoes of Eolis tilemap format
// (EOE-TILEMAP w=16 h=13, then 13 rows of 16 hex tiles), which can be copied from and pasted into the editor.
//
// A world's screens are replaced only when the screen shuffle connects that world anew: the edits (ladders,
// filled dead ends, the arrow to the sky spring) are made for the shuffled worlds.

namespace FaxanaduRando.Randomizer
{
    internal static class UpdatedScreens
    {
        public sealed record Edited(int Area, string World, int Screen, ScreenTilemap Tilemap);

        private static readonly IReadOnlyDictionary<string, int> Areas = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Eolis"] = ScreenTables.AreaEolis,
            ["Trunk"] = ScreenTables.AreaTrunk,
            ["Mist"] = ScreenTables.AreaMist,
            ["Towns"] = ScreenTables.AreaTowns,
            ["Buildings"] = ScreenTables.AreaBuildings,
            ["Branch"] = ScreenTables.AreaBranch,
            ["Dartmoor"] = ScreenTables.AreaDartmoor,
            ["Zenis"] = ScreenTables.AreaEvilOnesLair,
        };

        private static List<Edited>? all;

        // every edited screen in the data
        public static IReadOnlyList<Edited> All => all ??= Parse(ReadResource());

        private static string ReadResource()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("UpdatedScreens.txt")
                ?? throw new InvalidOperationException("The UpdatedScreens.txt resource is missing");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        // the screens in the text: a "World Number" line, then the screen's tilemap up to the next such line
        public static List<Edited> Parse(string text)
        {
            var result = new List<Edited>();
            var header = new Regex(@"^\s*([A-Za-z]+)\s+(\d+)\s*$");
            string? world = null;
            int screen = 0;
            var lines = new List<string>();

            void Flush()
            {
                if (world == null) return;
                if (!Areas.TryGetValue(world, out int area))
                    throw new FormatException($"Unknown world in the updated screens: {world}");
                result.Add(new Edited(area, world, screen, new ScreenTilemap(string.Join("\n", lines))));
            }

            foreach (string line in text.Split('\n'))
            {
                var match = header.Match(line);
                if (match.Success)
                {
                    Flush();
                    world = match.Groups[1].Value;
                    screen = int.Parse(match.Groups[2].Value);
                    lines.Clear();
                }
                else if (world != null)
                {
                    lines.Add(line);
                }
            }

            Flush();
            return result;
        }

        public static ScreenTilemap Copy(ScreenTilemap tilemap)
        {
            var copy = new ScreenTilemap();
            for (int y = 0; y < ScreenTilemap.Height; y++)
                for (int x = 0; x < ScreenTilemap.Width; x++)
                    copy[x, y] = tilemap[x, y];
            return copy;
        }

        // replace the edited screens of the given areas. returns the spoiler lines
        public static List<string> Apply(ScreenTilemaps tilemaps, ICollection<int> areas)
        {
            var spoiler = new List<string>();
            foreach (var group in All.Where(e => areas.Contains(e.Area)).GroupBy(e => e.Area))
            {
                foreach (var edited in group)
                {
                    if (edited.Screen >= tilemaps[edited.Area].Count)
                        throw new InvalidOperationException($"{edited.World} has no screen {edited.Screen}");
                    // a copy: the passes after the screen shuffle change the tiles in place
                    tilemaps[edited.Area][edited.Screen] = Copy(edited.Tilemap);
                }

                var first = group.First();
                spoiler.Add($"{first.World.ToUpperInvariant()} SCREENS UPDATED: {string.Join(" ", group.Select(e => e.Screen))}");
            }
            return spoiler;
        }
    }
}
