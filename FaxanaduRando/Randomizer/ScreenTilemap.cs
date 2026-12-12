using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;

namespace FaxanaduRando.Randomizer
{
    public class ScreenTilemap
    {
        public const int Width = 16;
        public const int Height = 13;

        private readonly byte[,] tiles = new byte[Height, Width];

        // default constructor - adds a tilemap with 16x13 zeroes
        public ScreenTilemap()
        {
        }

        // constructor taking a 16x13 string of non-prefixed hex values (EoE-paste)
        public ScreenTilemap(string text)
        {
            var rows = ParseTilemap(text);

            if (rows.Count != Height || rows[0].Length != Width)
                throw new FormatException($"Expected a {Width}x{Height} tilemap");

            for (int y = 0; y < Height; ++y)
                for (int x = 0; x < Width; ++x)
                    tiles[y, x] = rows[y][x];
        }

        // constructor taking file and file offset, and parses a screen from that point
        public ScreenTilemap(byte[] content, int offset = 0, bool compressed = true)
        {
            int bit_offset = offset * 8;

            for (int idx = 0; idx < Width * Height; ++idx)
            {
                byte tile;

                if (compressed)
                {
                    int control = ReadBits(content, ref bit_offset, 2);

                    tile = control switch
                    {
                        0 => GetLinear(idx - 1),
                        1 => GetLinear(idx - Width),
                        2 => GetLinear(idx - Width - 1),
                        3 => (byte)ReadBits(content, ref bit_offset, 8),
                        _ => throw new InvalidOperationException()
                    };
                }
                else
                    tile = content[offset + idx];

                tiles[idx / Width, idx % Width] = tile;
            }
        }

        // updates a rectangular area at (x, y) with a sub-screen EoE-paste
        public void UpdateScreen(string text, int x, int y)
        {
            var rows = ParseTilemap(text);

            int w = rows[0].Length;
            int h = rows.Count;

            if (x < 0 || y < 0 || x > Width - w || y > Height - h)
                throw new ArgumentException("Tilemap section exceeds screen bounds");

            for (int dy = 0; dy < h; ++dy)
                for (int dx = 0; dx < w; ++dx)
                    tiles[y + dy, x + dx] = rows[dy][dx];
        }

        public byte[] GetBytes(bool compressed = true)
        {
            var data = new List<byte>();
            int bit_offset = 0;

            for (int idx = 0; idx < Width * Height; ++idx)
            {
                byte tile = GetLinear(idx);

                if (!compressed)
                    data.Add(tile);
                else if (idx >= 1 && tile == GetLinear(idx - 1))
                    WriteBits(data, ref bit_offset, 0b00, 2);
                else if (idx >= Width && tile == GetLinear(idx - Width))
                    WriteBits(data, ref bit_offset, 0b01, 2);
                else if (idx >= Width + 1 && tile == GetLinear(idx - Width - 1))
                    WriteBits(data, ref bit_offset, 0b10, 2);
                else
                {
                    WriteBits(data, ref bit_offset, 0b11, 2);
                    WriteBits(data, ref bit_offset, tile, 8);
                }
            }

            return data.ToArray();
        }

        private byte GetLinear(int idx)
        {
            return tiles[idx / Width, idx % Width];
        }

        private static int ReadBits(byte[] content, ref int bit_offset, int count)
        {
            int result = 0;

            for (int i = 0; i < count; ++i)
            {
                result <<= 1;
                result |= (content[bit_offset / 8] >> (7 - bit_offset % 8)) & 1;
                ++bit_offset;
            }

            return result;
        }

        private static void WriteBits(List<byte> data, ref int bit_offset, int value, int count)
        {
            for (int i = count - 1; i >= 0; --i)
            {
                if (bit_offset % 8 == 0)
                    data.Add(0);

                int bit = (value >> i) & 1;

                data[bit_offset / 8] |= (byte)(bit << (7 - bit_offset % 8));

                ++bit_offset;
            }
        }

        public byte this[int x, int y]
        {
            get => tiles[y, x];
            set => tiles[y, x] = value;
        }

        // helper which parses an EoE tilemap-paste
        private static List<byte[]> ParseTilemap(string text)
        {
            var rows = new List<byte[]>();

            foreach (string line in text.Split('\n'))
            {
                string row = line.Trim();

                if (row.Length == 0)
                    continue;

                if (rows.Count == 0 && row.StartsWith("EOE-TILEMAP"))
                    continue;

                string[] tokens = row.Split(
                    new[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);

                var data = new byte[tokens.Length];

                for (int i = 0; i < tokens.Length; ++i)
                    data[i] = Convert.ToByte(tokens[i], 16);

                if (rows.Count > 0 && data.Length != rows[0].Length)
                    throw new FormatException("Inconsistent tilemap row width");

                rows.Add(data);
            }

            if (rows.Count == 0)
                throw new FormatException("Empty tilemap");

            return rows;
        }
    }

    public class ScreenTilemaps
    {
        public const int WorldCount = 8;
        // banks reserved for compressed screen tilemap data
        // each world must reside entirely within a single bank
        // but several worlds may share the same bank.
        private static readonly int[] TilemapBanks = { 0, 1, 2 };

        private readonly List<List<ScreenTilemap>> worlds = new();

        public ScreenTilemaps(byte[] content)
        {
            int world_to_bank = Section.GetOffset(15, ROM.WorldToTilemapBankTable);
            int world_to_ptr_idx = Section.GetOffset(15, ROM.WorldToTilemapPtrIndexTable);

            for (int world = 0; world < WorldCount; ++world)
            {
                worlds.Add(new List<ScreenTilemap>());

                int bank = content[world_to_bank + world];
                int ptr_idx = content[world_to_ptr_idx + world];

                int master_ptr = 0x10 + bank * 0x4000 + ptr_idx * 2;

                foreach (int offset in GetScreenPointers(content, master_ptr))
                    worlds[world].Add(new ScreenTilemap(content, offset));
            }
        }

        // tilemap ptrs are bank-relative (translating cpu addr $8000 to $0000)
        private static int GetPointerAddress(byte[] content, int offset)
        {
            int value = content[offset] | (content[offset + 1] << 8);
            int bank_start = 0x10 + ((offset - 0x10) / 0x4000) * 0x4000;

            return bank_start + value;
        }

        // read screen ptrs until we hit screen data as we don't know screen count a priori
        private static List<int> GetScreenPointers(byte[] content, int world_ptr)
        {
            var result = new List<int>();

            int ptr = GetPointerAddress(content, world_ptr);
            int start_dest_offset = GetPointerAddress(content, ptr);

            while (ptr < start_dest_offset)
            {
                result.Add(GetPointerAddress(content, ptr));
                ptr += 2;
            }

            return result;
        }

#if DEBUG

        public ScreenTilemaps(string folder, bool compressed = false)
        {
            for (int world = 0; world < WorldCount; ++world)
                worlds.Add(new List<ScreenTilemap>());

            string[] files = Directory.GetFiles(folder, "world-*-screen-*.bin");
            Array.Sort(files, StringComparer.Ordinal);

            foreach (string path in files)
            {
                var match = Regex.Match(Path.GetFileName(path),
                    @"^world-(\d)-screen-(\d{3})\.bin$");

                if (!match.Success)
                    throw new InvalidOperationException($"Invalid tilemap filename: {path}");

                int world = int.Parse(match.Groups[1].Value);
                int screen = int.Parse(match.Groups[2].Value);

                if (world >= WorldCount)
                    throw new InvalidOperationException($"Invalid world index: {path}");

                if (screen != worlds[world].Count)
                    throw new InvalidOperationException($"Unexpected screen index: {path}");

                byte[] data = File.ReadAllBytes(path);

                if (!compressed && data.Length != ScreenTilemap.Width * ScreenTilemap.Height)
                    throw new InvalidOperationException($"Invalid tilemap size: {path}");

                worlds[world].Add(new ScreenTilemap(data, compressed: compressed));
            }
        }

        public void ExportTilemaps(string folder, bool compressed = false)
        {
            Directory.CreateDirectory(folder);

            for (int world = 0; world < worlds.Count; ++world)
            {
                for (int screen = 0; screen < worlds[world].Count; ++screen)
                {
                    string path = Path.Combine(folder, $"world-{world:D1}-screen-{screen:D3}.bin");
                    File.WriteAllBytes(path, worlds[world][screen].GetBytes(compressed));
                }
            }
        }
#endif

        public List<ScreenTilemap> this[int world] => worlds[world];

        // precompress and deduplicate the tilemaps of a world before packing.
        // each screen retains its own pointer, but identical tilemaps within
        // a world share the same compressed data
        // this allows us to calculate the exact ROM space required by each
        // world independently of its eventual bank assignment
        private class PackedWorld
        {
            public readonly List<byte[]> UniqueTilemaps = new();
            public readonly List<int> ScreenToTilemap = new();

            // includes master ptr, screen ptrs and unique compressed tilemaps
            public int Size { get; private set; } = 2;

            public PackedWorld(List<ScreenTilemap> screens)
            {
                if (screens.Count == 0)
                    throw new InvalidOperationException("Cannot pack an empty world");

                foreach (var screen in screens)
                {
                    byte[] data = screen.GetBytes();

                    int idx = UniqueTilemaps.FindIndex(existing => existing.SequenceEqual(data));

                    if (idx == -1)
                    {
                        idx = UniqueTilemaps.Count;
                        UniqueTilemaps.Add(data);
                        Size += data.Length;
                    }

                    ScreenToTilemap.Add(idx);
                    Size += 2;
                }
            }
        }

        // find a bank assignment for all worlds using recursive backtracking.
        // worlds are considered in their original order and placed in the
        // first bank with sufficient remaining space. if a subsequent world
        // cannot be placed, earlier assignments are reconsidered.
        // in other words; if a packing exists it will be found
        private static bool PackWorldsRecursively(PackedWorld[] packed_worlds, int world,
                int[] used_sizes, int[] assignments, int max_bank_size)
        {
            if (world == packed_worlds.Length)
                return true;

            int size = packed_worlds[world].Size;

            for (int bank = 0; bank < used_sizes.Length; ++bank)
            {
                if (used_sizes[bank] + size > max_bank_size)
                    continue;

                assignments[world] = bank;
                used_sizes[bank] += size;

                if (PackWorldsRecursively(packed_worlds, world + 1,
                    used_sizes, assignments, max_bank_size))
                    return true;

                // backtrack
                used_sizes[bank] -= size;
                assignments[world] = -1;

                // all empty banks are interchangeable, eliminates redundant permutations
                // also implicitly ensures world 0 tilemaps are always stored in bank 0
                if (used_sizes[bank] == 0)
                    break;
            }

            return false;
        }

        //  Tilemap bank layout:
        //
        //   master ptr table (one pointer per world in this bank)
        //   world A screen pointer table
        //   world A compressed tilemaps
        //   world B screen pointer table
        //   world B compressed tilemaps
        //   ...etc...
        //
        // all ptrs are relative to the beginning of the bank (cpu addr-$8000)
        private static byte[] EncodeBank(PackedWorld[] packed_worlds, List<int> bank_worlds)
        {
            // reserve space for master ptrs
            var data = new List<byte>(new byte[bank_worlds.Count * 2]);

            for (int i = 0; i < bank_worlds.Count; ++i)
            {
                var world = packed_worlds[bank_worlds[i]];

                // master ptr to the world's screen ptr table
                int ptr_table = data.Count;
                WritePointer(data, i * 2, ptr_table);

                // reserve space for screen ptrs
                data.AddRange(new byte[world.ScreenToTilemap.Count * 2]);

                // unique tilemaps are stored in order of first occurrence.
                // this ensures that the first screen ptr points immediately
                // past the screen ptr table, allowing the number of screens
                // to be inferred when reading the ROM (as is the case with the vanilla data)
                var tilemap_offsets = new List<int>();

                foreach (byte[] tilemap in world.UniqueTilemaps)
                {
                    tilemap_offsets.Add(data.Count);
                    data.AddRange(tilemap);
                }

                // populate the screen ptr table
                for (int s = 0; s < world.ScreenToTilemap.Count; ++s)
                {
                    int offset = tilemap_offsets[world.ScreenToTilemap[s]];
                    WritePointer(data, ptr_table + s * 2, offset);
                }
            }

            return data.ToArray();
        }

        private static void WritePointer(List<byte> data, int offset, int value)
        {
            data[offset] = (byte)(value & 0xff);
            data[offset + 1] = (byte)(value >> 8);
        }

        // rebuild the entire tilemap subsystem from the current screen data.
        // a possible packing is found via an exhaustive recursive search and
        // the world-to-bank and master ptr index tables are updated accordingly
        public void PatchTilemaps(byte[] content)
        {
            const int max_bank_size = 0x4000;
            var banks = TilemapBanks;

            foreach (int bank in banks)
            {
                if (bank < 0 || bank >= content[4] ||
                    0x10 + (bank + 1) * 0x4000 > content.Length)
                    throw new ArgumentException($"Invalid tilemap bank: {bank}");
            }

            // prepare compressed and deduplicated world data
            var packed_worlds = new PackedWorld[WorldCount];

            for (int world = 0; world < WorldCount; ++world)
                packed_worlds[world] = new PackedWorld(worlds[world]);

            // find a valid packing
            var used_sizes = new int[banks.Length];
            var assignments = new int[WorldCount];

            Array.Fill(assignments, -1);

            if (!PackWorldsRecursively(packed_worlds, 0,
                used_sizes, assignments, max_bank_size))
                throw new InvalidOperationException("Unable to pack tilemaps into available banks");

            // encode all occupied banks
            var bank_data = new byte[banks.Length][];
            var world_to_bank = new byte[WorldCount];
            var world_to_ptr_idx = new byte[WorldCount];

            for (int b = 0; b < banks.Length; ++b)
            {
                var bank_worlds = new List<int>();

                for (int world = 0; world < WorldCount; ++world)
                    if (assignments[world] == b)
                        bank_worlds.Add(world);

                if (bank_worlds.Count == 0)
                    continue;

                bank_data[b] = EncodeBank(packed_worlds, bank_worlds);

                for (int i = 0; i < bank_worlds.Count; ++i)
                {
                    world_to_bank[bank_worlds[i]] = (byte)banks[b];
                    world_to_ptr_idx[bank_worlds[i]] = (byte)i;
                }
            }

            // patch tilemap banks
            for (int b = 0; b < banks.Length; ++b)
            {
                if (bank_data[b] != null)
                    Array.Copy(bank_data[b], 0, content,
                        0x10 + banks[b] * 0x4000, bank_data[b].Length);
            }

            // patch world-to-bank and world-to-master-ptr-index tables
            Array.Copy(world_to_bank, 0, content,
                Section.GetOffset(15, ROM.WorldToTilemapBankTable), WorldCount);

            Array.Copy(world_to_ptr_idx, 0, content,
                Section.GetOffset(15, ROM.WorldToTilemapPtrIndexTable), WorldCount);
        }

    }

}
