using FaxanaduRando.RegressionTests;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// the randomizer's options are global state, so the tests must not run at the same time
[assembly: DoNotParallelize]

namespace FaxanaduRando.Tests
{
    // The checks of FaxanaduRando.RegressionTests, as tests for Visual Studio's Test Explorer (or dotnet test).
    // They need the original ROM, which isn't in the repository: by default
    // FaxanaduRando.RegressionTests\TestData\Faxanadu.nes, found by walking up from the test's folder, or the file
    // the FAXANADU_ROM environment variable names. Without it the tests are skipped (inconclusive).
    // Each test's report (what the command line tool prints) is in its output in Test Explorer.
    [TestClass]
    public sealed class RandomizerTests
    {
        private static string RomFile()
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                string candidate = Path.Combine(dir.FullName, "FaxanaduRando.RegressionTests", "TestData", "Faxanadu.nes");
                if (File.Exists(candidate))
                    return candidate;
            }

            string? fromEnvironment = Environment.GetEnvironmentVariable("FAXANADU_ROM");
            if (!string.IsNullOrEmpty(fromEnvironment))
            {
                if (!File.Exists(fromEnvironment))
                    Assert.Inconclusive($"FAXANADU_ROM names a file that doesn't exist: {fromEnvironment}");
                return fromEnvironment;
            }

            Assert.Inconclusive("ROM not found, put it at FaxanaduRando.RegressionTests\\TestData\\Faxanadu.nes, " +
                "or set FAXANADU_ROM to its path.");
            return null!;
        }

        // the regression dataset of this build configuration (dataset-debug.json or dataset-release.json): every
        // test in it gives the same ROM, spoiler log, file name suffix or error as when the dataset was made
        [TestMethod]
        [Timeout(30 * 60 * 1000)]
        public void RegressionDataset_OutputsAreUnchanged()
        {
            Assert.AreEqual(0, Program.Verify(RomFile()), "Some regression tests failed: see the test's output for which.");
        }

        // the screen shuffle on 100 seeds: screen randomization never fails, and with Update screens on and off
        // every candidate screen is used in some seed (see ScreenShuffleTest)
        [TestMethod]
        [Timeout(30 * 60 * 1000)]
        public void ScreenShuffle_SucceedsAndUsesEveryCandidate()
        {
            Assert.AreEqual(0, ScreenShuffleTest.Run(RomFile(), 100, 0), "The screen shuffle test failed: see the test's output for why.");
        }
    }
}
