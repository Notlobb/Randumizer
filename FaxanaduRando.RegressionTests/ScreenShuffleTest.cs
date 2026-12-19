using FaxanaduRando.Randomizer;

namespace FaxanaduRando.RegressionTests
{
    /* **************************************************************************
     * Screen shuffle test: RegressionTests screens <rom.nes> [count] [meta-seed]
     *
     * Randomizes count seeds (random flags, as for generate, with the screen
     * setting cycling through the three settings that shuffle screens), each with
     * Update screens on and off, and checks:
     *
     *  - that screen randomization never fails ("Screen randomization failed", or
     *    any error that isn't a RandomizationException). Other randomization
     *    failures, such as item randomization, are counted but not held against
     *    the screens.
     *  - that every candidate screen (each world's GetCandidates, with Update
     *    screens on and off: the lists differ) is used in at least one seed in
     *    which its world is shuffled: a candidate that is never used has no
     *    workable partners among the other screens (its edge tiles fit too few of
     *    them). This needs enough seeds: a world must be shuffled in at least
     *    MinimumSeedsForUsage seeds (the three settings take turns, so 100 seeds
     *    give 65 for the core worlds), else an unused candidate is only a warning.
     *
     * The community screens (CommunityScreens) are counted as candidates too,
     * marked "(community)": each in the seeds its world is shuffled with
     * Community screens on (a random flag here), so their usage is a share of
     * those seeds. One that is never used is only a warning, as it is player
     * content rather than a world that can't be connected.
     *
     * Candidates used rarely are listed too, but don't fail the test, and the
     * RarestCount least used candidates with Update screens on, and then with
     * it off, are shown in tables with their usage with both. Then, for each
     * setting, the links from the lair's final door room (Zenis screen 1) and
     * how often each is made, and its distance from the entrance. Exits with
     * 0 when all is well and 1 otherwise. Failing seeds are listed with their flags
     * so they can be reproduced in the randomizer.
     **************************************************************************** */
    internal static class ScreenShuffleTest
    {
        // candidates used in fewer seeds than this (percent) are listed as rarely used
        private const int RarelyUsedPercent = 10;

        // how many of the least used candidates to list in a table per setting after the usage stats
        private const int RarestCount = 3;

        // a candidate that is never used only fails the test when its world was shuffled in at least this many
        // seeds: with fewer, a rarely used candidate can miss them all by chance, so it is only a warning
        private const int MinimumSeedsForUsage = 50;

        private static readonly GeneralOptions.ScreenRandomization[] Modes =
        {
            GeneralOptions.ScreenRandomization.AllWorlds,
            GeneralOptions.ScreenRandomization.AllWorldsExceptEolis,
            GeneralOptions.ScreenRandomization.EolisAndZenisOnly,
        };

        private static readonly bool[] UpdateScreensSettings = { true, false };

        // the scroll table's directions, in its order
        private static readonly string[] DirectionNames = { "left", "right", "up", "down" };

        private sealed record World(string Name, int Area, Func<byte[], Level> Create, Func<bool> Shuffled);

        private static readonly World[] Worlds =
        {
            new("Eolis", ScreenTables.AreaEolis, c => new Eolis(WorldNumber.Eolis, c), Util.EolisScreensRandomized),
            new("Trunk", ScreenTables.AreaTrunk, c => new Trunk(WorldNumber.Trunk, c), Util.AllCoreWorldScreensRandomized),
            new("Mist", ScreenTables.AreaMist, c => new Mist(WorldNumber.Mist, c), Util.AllCoreWorldScreensRandomized),
            new("Branch", ScreenTables.AreaBranch, c => new Branch(WorldNumber.Branch, c), Util.AllCoreWorldScreensRandomized),
            new("Dartmoor", ScreenTables.AreaDartmoor, c => new Dartmoor(WorldNumber.Dartmoor, c), Util.AllCoreWorldScreensRandomized),
            new("Zenis", ScreenTables.AreaEvilOnesLair, c => new Zenis(WorldNumber.EvilOnesLair, c), Util.ZenisScreensRandomized),
        };

        // the usage of one Update screens setting's candidates
        private sealed class Usage
        {
            public Dictionary<int, List<int>> Candidates { get; } = new();
            public Dictionary<int, Dictionary<int, int>> Used { get; } = Worlds.ToDictionary(w => w.Area, w => new Dictionary<int, int>());
            public Dictionary<int, int> ShuffledSeeds { get; } = Worlds.ToDictionary(w => w.Area, w => 0);
            // each world's community screens (their screen numbers, after the world's own screens)
            public Dictionary<int, List<int>> Community { get; } = new();
            // how many seeds each community screen was in: its world shuffled with Community screens on
            public Dictionary<int, Dictionary<int, int>> Offered { get; } = Worlds.ToDictionary(w => w.Area, w => new Dictionary<int, int>());
            // the links from the lair's final door room (screen 1), as "down to 6", and how many seeds have each
            public Dictionary<string, int> FinalDoorRoomLinks { get; } = new();
            // the final door room's distance from the entrance (the fewest links between them; -1 when it can't be
            // reached), and how many seeds have each
            public Dictionary<int, int> FinalDoorRoomDistances { get; } = new();
            public int Built { get; set; }
        }

        private static string SettingName(bool updateScreens) => $"Update screens {(updateScreens ? "on" : "off")}";

        public static int Run(string romFile, int count, int metaSeed)
        {
            Console.WriteLine($"Screen shuffle test using '{romFile}': {count} seeds, meta-seed {metaSeed}");
            byte[] inputRom = File.ReadAllBytes(romFile);

            // each world's candidate screens, from the world itself, for each Update screens setting, and its community
            // screens, numbered after its own screens as CommunityScreens adds them
            var originalTilemaps = new ScreenTilemaps(inputRom);
            var usage = new Dictionary<bool, Usage>();
            foreach (bool updateScreens in UpdateScreensSettings)
            {
                GeneralOptions.RandomizeScreens = GeneralOptions.ScreenRandomization.AllWorlds;
                GeneralOptions.UpdateScreens = updateScreens;
                usage[updateScreens] = new Usage();
                foreach (var world in Worlds)
                {
                    usage[updateScreens].Candidates[world.Area] = world.Create((byte[])inputRom.Clone()).GetCandidates(new Random(0))
                        .Select(s => (int)s.Number).Distinct().OrderBy(n => n).ToList();
                    usage[updateScreens].Community[world.Area] = Enumerable.Range(originalTilemaps[world.Area].Count,
                        CommunityScreens.All.Count(c => c.Area == world.Area)).ToList();
                }
            }

            var screenFailures = new List<string>();
            var otherFailures = new Dictionary<string, int>();

            var metaRandom = new Random(metaSeed);
            for (int i = 0; i < count; i++)
            {
                if (i == 0 || (i + 1) % 10 == 0 || i + 1 == count)
                {
                    Console.WriteLine($"[{i + 1}/{count}]");
                }

                int seed = metaRandom.Next();
                var settings = FlagsCodec.GenerateRandom(metaRandom, false);
                var mode = Modes[i % Modes.Length];

                foreach (bool updateScreens in UpdateScreensSettings)
                {
                    FlagsCodec.ApplySettings(settings);
                    GeneralOptions.RandomizeScreens = mode;
                    GeneralOptions.UpdateScreens = updateScreens;
                    string flags = FlagsCodec.Serialize();
                    string name = $"seed {seed}, flags {flags} ({mode}, {SettingName(updateScreens)})";

                    byte[] rom;
                    try
                    {
                        rom = new Randomizer.Randomizer().Randomize(inputRom, Array.Empty<string>(), flags, seed).Rom;
                    }
                    catch (RandomizationException ex) when (ex.Message != "Screen randomization failed")
                    {
                        otherFailures[ex.Message] = otherFailures.GetValueOrDefault(ex.Message) + 1;
                        continue;
                    }
                    catch (Exception ex)
                    {
                        screenFailures.Add($"{name}: {ex.Message}");
                        continue;
                    }

                    var counts = usage[updateScreens];
                    counts.Built++;
                    var prg = ScreenTables.Prg(rom);
                    var tilemaps = new ScreenTilemaps(rom);
                    foreach (var world in Worlds.Where(w => w.Shuffled()))
                    {
                        counts.ShuffledSeeds[world.Area]++;
                        int scroll = DoorTables.Scroll(prg, world.Area), screens = tilemaps[world.Area].Count;
                        foreach (int screen in counts.Candidates[world.Area])
                        {
                            if (IsLinked(prg, scroll, screens, screen))
                            {
                                counts.Used[world.Area][screen] = counts.Used[world.Area].GetValueOrDefault(screen) + 1;
                            }
                        }

                        if (GeneralOptions.CommunityScreens)
                        {
                            foreach (int screen in counts.Community[world.Area])
                            {
                                counts.Offered[world.Area][screen] = counts.Offered[world.Area].GetValueOrDefault(screen) + 1;
                                if (IsLinked(prg, scroll, screens, screen))
                                {
                                    counts.Used[world.Area][screen] = counts.Used[world.Area].GetValueOrDefault(screen) + 1;
                                }
                            }
                        }

                        if (world.Area == ScreenTables.AreaEvilOnesLair)
                        {
                            for (int direction = 0; direction < 4; direction++)
                            {
                                int to = prg[scroll + Zenis.FinalDoorRoom * 4 + direction];
                                if (to < screens)
                                {
                                    string link = $"{DirectionNames[direction]} to {to}";
                                    counts.FinalDoorRoomLinks[link] = counts.FinalDoorRoomLinks.GetValueOrDefault(link) + 1;
                                }
                            }

                            int distance = Distance(prg, scroll, screens, Zenis.ZenisEntrance, Zenis.FinalDoorRoom);
                            counts.FinalDoorRoomDistances[distance] = counts.FinalDoorRoomDistances.GetValueOrDefault(distance) + 1;
                        }
                    }
                }
            }

            var neverUsed = new List<string>();
            var communityNeverUsed = new List<string>();
            var unusedTooFewSeeds = new List<string>();
            var rarelyUsed = new List<string>();
            // each candidate's usage (percent) per Update screens setting, for the rarest candidates table
            var percentages = new Dictionary<string, Dictionary<bool, int>>();
            foreach (bool updateScreens in UpdateScreensSettings)
            {
                var counts = usage[updateScreens];
                Console.WriteLine();
                Console.WriteLine($"Candidate usage with {SettingName(updateScreens)} ({counts.Built} seeds built):");
                foreach (var world in Worlds)
                {
                    var community = counts.Community[world.Area];
                    var candidates = counts.Candidates[world.Area].Concat(community).ToList();
                    if (candidates.Count == 0)
                    {
                        continue;
                    }

                    // the seeds a candidate could be used in: its world shuffled (and, for a community screen, with
                    // Community screens on)
                    int Seeds(int screen) => community.Contains(screen) ? counts.Offered[world.Area].GetValueOrDefault(screen) : counts.ShuffledSeeds[world.Area];
                    int Percent(int screen) => Seeds(screen) == 0 ? 0 : 100 * counts.Used[world.Area].GetValueOrDefault(screen) / Seeds(screen);
                    string Name(int screen) => $"{world.Name} {screen}{(community.Contains(screen) ? " (community)" : "")}";
                    string line = $"  {world.Name} (shuffled in {counts.ShuffledSeeds[world.Area]} seeds): " +
                        string.Join(" ", counts.Candidates[world.Area].Select(s => $"{s}:{Percent(s)}%"));
                    if (community.Count > 0)
                    {
                        line += $"; community (in {Seeds(community[0])} seeds): " + string.Join(" ", community.Select(s => $"{s}:{Percent(s)}%"));
                    }
                    Console.WriteLine(line);

                    foreach (int screen in candidates.Where(s => Seeds(s) > 0))
                    {
                        string screenName = Name(screen);
                        if (!percentages.TryGetValue(screenName, out var byUpdateScreens))
                        {
                            percentages[screenName] = byUpdateScreens = new Dictionary<bool, int>();
                        }

                        byUpdateScreens[updateScreens] = Percent(screen);
                    }

                    foreach (int screen in candidates.Where(s => Seeds(s) > 0))
                    {
                        string label = $"{Name(screen)} ({SettingName(updateScreens)})";
                        if (!counts.Used[world.Area].ContainsKey(screen))
                        {
                            (Seeds(screen) < MinimumSeedsForUsage ? unusedTooFewSeeds : community.Contains(screen) ? communityNeverUsed : neverUsed).Add(label);
                        }
                        else if (Percent(screen) < RarelyUsedPercent)
                        {
                            rarelyUsed.Add($"{label}: {Percent(screen)}%");
                        }
                    }
                }
            }

            PrintRarest(percentages);
            PrintFinalDoorRoomLinks(usage);

            Console.WriteLine();
            if (otherFailures.Count > 0)
            {
                Console.WriteLine("Other randomization failures (not counted against the screens): " +
                    string.Join("; ", otherFailures.Select(f => $"{f.Key} x{f.Value}")));
            }

            if (rarelyUsed.Count > 0)
            {
                Console.WriteLine($"Rarely used candidates (under {RarelyUsedPercent}%): {string.Join(", ", rarelyUsed)}");
            }

            if (communityNeverUsed.Count > 0)
            {
                Console.WriteLine($"Community screens never used (not counted against the screens): {string.Join(", ", communityNeverUsed)}");
            }

            if (unusedTooFewSeeds.Count > 0)
            {
                Console.WriteLine($"Unused candidates, in worlds shuffled in fewer than {MinimumSeedsForUsage} seeds (run more seeds to check them): " +
                    string.Join(", ", unusedTooFewSeeds));
            }

            foreach (string failure in screenFailures)
            {
                Console.WriteLine($"SCREEN RANDOMIZATION FAILED: {failure}");
            }

            if (neverUsed.Count > 0)
            {
                Console.WriteLine($"NEVER USED CANDIDATES: {string.Join(", ", neverUsed)}");
            }

            bool passed = screenFailures.Count == 0 && neverUsed.Count == 0;
            Console.WriteLine(passed
                ? "Screen shuffle test passed."
                : $"Screen shuffle test failed: {screenFailures.Count} screen randomization failures, {neverUsed.Count} candidates never used.");
            return passed ? 0 : 1;
        }

        // prints, for each Update screens setting, the candidates with the lowest usage with that setting, with
        // their usage with both settings ("-" where the screen isn't a candidate with that setting)
        private static void PrintRarest(Dictionary<string, Dictionary<bool, int>> percentages)
        {
            const string screenHeader = "Screen";
            var headers = UpdateScreensSettings.Select(SettingName).ToList();
            foreach (bool sortedBy in UpdateScreensSettings)
            {
                var rarest = percentages
                    .Where(p => p.Value.ContainsKey(sortedBy))
                    .OrderBy(p => p.Value[sortedBy])
                    .Take(RarestCount)
                    .ToList();
                if (rarest.Count == 0)
                {
                    continue;
                }

                int screenWidth = Math.Max(screenHeader.Length, rarest.Max(p => p.Key.Length));
                Console.WriteLine();
                Console.WriteLine($"Rarest {rarest.Count} candidates with {SettingName(sortedBy)}:");
                Console.WriteLine($"  {screenHeader.PadRight(screenWidth)}  {string.Join("  ", headers)}");
                foreach (var (screen, byUpdateScreens) in rarest)
                {
                    var cells = UpdateScreensSettings.Select((updateScreens, i) =>
                        (byUpdateScreens.TryGetValue(updateScreens, out int percent) ? $"{percent}%" : "-").PadRight(headers[i].Length));
                    Console.WriteLine($"  {screen.PadRight(screenWidth)}  {string.Join("  ", cells).TrimEnd()}");
                }
            }
        }

        // prints, for each Update screens setting, the links from the lair's final door room (screen 1) and how
        // often each is made: the share is of the seeds in which the lair is shuffled
        private static void PrintFinalDoorRoomLinks(Dictionary<bool, Usage> usage)
        {
            foreach (bool updateScreens in UpdateScreensSettings)
            {
                var counts = usage[updateScreens];
                int seeds = counts.ShuffledSeeds[ScreenTables.AreaEvilOnesLair];
                if (seeds == 0)
                {
                    continue;
                }

                Console.WriteLine();
                Console.WriteLine($"Zenis screen {Zenis.FinalDoorRoom} links with {SettingName(updateScreens)} (lair shuffled in {seeds} seeds):");
                var links = counts.FinalDoorRoomLinks.OrderByDescending(l => l.Value).ThenBy(l => l.Key).ToList();
                int width = links.Select(l => l.Key.Length).DefaultIfEmpty(0).Max();
                foreach (var (link, times) in links)
                {
                    Console.WriteLine($"  {link.PadRight(width)}  {times,3}  {100 * times / seeds,3}%");
                }

                Console.WriteLine($"  distance from the entrance (screen {Zenis.ZenisEntrance}), in links: " +
                    string.Join(", ", counts.FinalDoorRoomDistances.OrderBy(d => d.Key)
                        .Select(d => $"{(d.Key < 0 ? "unreachable" : d.Key.ToString())}: {d.Value}")));
            }
        }

        // the fewest links from one screen to another, following the scroll table; -1 when it can't be reached
        private static int Distance(byte[] prg, int scroll, int screens, int from, int to)
        {
            var distances = new Dictionary<int, int> { [from] = 0 };
            var queue = new Queue<int>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                int screen = queue.Dequeue();
                if (screen == to)
                {
                    return distances[screen];
                }

                for (int direction = 0; direction < 4; direction++)
                {
                    int next = prg[scroll + screen * 4 + direction];
                    if (next < screens && distances.TryAdd(next, distances[screen] + 1))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            return -1;
        }

        // whether a screen is linked to or from any screen of its world
        private static bool IsLinked(byte[] prg, int scroll, int screens, int screen)
        {
            for (int direction = 0; direction < 4; direction++)
            {
                if (prg[scroll + screen * 4 + direction] < screens)
                {
                    return true;
                }
            }

            for (int other = 0; other < screens; other++)
            {
                for (int direction = 0; direction < 4; direction++)
                {
                    if (prg[scroll + other * 4 + direction] == screen)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
