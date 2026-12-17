using System;
using System.Collections.Generic;
using System.Text;

namespace FaxanaduRando.Randomizer
{
    public class Util
    {
        public static void ShuffleList<T>(List<T> items, int startIndex, int endIndex, Random random)
        {
            for (int i = startIndex; i < endIndex; i++)
            {
                int index = random.Next(startIndex, endIndex + 1);
                var temp = items[i];
                items[i] = items[index];
                items[index] = temp;
            }
        }

        public static bool EarlyFinishPossible()
        {
            return GeneralOptions.QuickSeed && (GeneralOptions.ShuffleWorlds || (GeneralOptions.ShuffleTowers && GeneralOptions.IncludeEvilOnesFortress));
        }

        public static bool GurusShuffled()
        {
            return GeneralOptions.MiscDoorSetting == GeneralOptions.MiscDoors.ShuffleIncludeTowns ||
                GeneralOptions.MiscDoorSetting == GeneralOptions.MiscDoors.ShuffleIncludeTownsExceptKeyShops;
        }

        public static bool KeyShopsShuffled()
        {
            return GeneralOptions.MiscDoorSetting == GeneralOptions.MiscDoors.ShuffleIncludeTowns ||
                GeneralOptions.MiscDoorSetting == GeneralOptions.MiscDoors.ShuffleIncludeTownsExceptGurus;
        }

        public static bool AllCoreWorldScreensRandomized()
        {
            return GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.AllWorlds ||
                   GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.AllWorldsExceptEolis;
        }

        public static bool EolisScreensRandomized()
        {
            return GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.AllWorlds ||
                   GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.EolisAndZenisOnly;
        }

        // Zenis (the Evil One's lair) is shuffled with every setting that shuffles screens
        public static bool ZenisScreensRandomized()
        {
            return GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.AllWorlds ||
                   GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.AllWorldsExceptEolis ||
                   GeneralOptions.RandomizeScreens == GeneralOptions.ScreenRandomization.EolisAndZenisOnly;
        }

        public static Dictionary<T1, T2> Reverse<T1, T2>(Dictionary<T2, T1> dictionary)
        {
            var reverse = new Dictionary<T1, T2>();
            foreach (var key in dictionary.Keys)
            {
                reverse.Add(dictionary[key], key);
            }

            return reverse;
        }

        public static int GetPointer(byte world, byte[] content, byte bank)
        {
            int bankOffset = Section.GetOffset(bank, 0x8000, 0x8000);
            byte b1 = content[bankOffset];
            byte b2 = content[bankOffset + 1];
            int levelOffset = world * 2;
            var bytes = new byte[] { b1, b2 };
            int pointer = BitConverter.ToUInt16(bytes, 0);

            b1 = content[bankOffset + pointer + levelOffset];
            b2 = content[bankOffset + pointer + levelOffset + 1];
            bytes = new byte[] { b1, b2 };
            pointer = BitConverter.ToUInt16(bytes, 0);

            return pointer;
        }

        public static int GetPointer(byte[] content, int offset)
        {
            byte b1 = content[offset];
            byte b2 = content[offset + 1];
            var bytes = new byte[] { b1, b2 };
            var pointer = BitConverter.ToUInt16(bytes, 0);

            return pointer;
        }

        // given (bank, cpu addr) of a ptr table, return the number of entries in the table
        // with cpu addr base cpuBase. if cpuBase is not given, normal base will be assumed
        // assumes the ptr table's pointed-to data follows immediately after the ptr table itself
        public static int GetPtrTableEntryCount(byte[] content, int bank,
            int cpuAddr, int? cpuBase = null)
        {
            int bankBase = bank == 15 || bank == 31 ? 0xC000 : 0x8000;
            int curOffset = Section.GetOffset(bank, cpuAddr);
            int zeroAddr = Section.GetOffset(bank, bankBase) - (cpuBase ?? bankBase);
            int minPtrValue = zeroAddr + BitConverter.ToUInt16(content, curOffset);
            int result = 0;

            while (curOffset < minPtrValue)
            {
                minPtrValue = Math.Min(minPtrValue,
                    zeroAddr + BitConverter.ToUInt16(content, curOffset));
                curOffset += 2;
                ++result;
            }

            return result;
        }

        // canonical 32-bit Fowler–Noll–Vo (FNV-1a) hash
        public static uint Fnv1aHash(string text)
        {
            const uint offsetBasis = 2166136261;
            const uint prime = 16777619;

            uint hash = offsetBasis;

            foreach (byte b in Encoding.UTF8.GetBytes(text))
            {
                hash ^= b;
                hash *= prime;
            }

            return hash;
        }
    }
}
