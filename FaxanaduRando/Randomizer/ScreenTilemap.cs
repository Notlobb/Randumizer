using System;
using System.Collections.Generic;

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

        private static void WriteBits(List<byte> data, ref int bit_offset,
    int value, int count)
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
    }

    public class ScreenTilemaps
    {
        public const int WorldCount = 8;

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

        public List<ScreenTilemap> this[int world] => worlds[world];
    }

}
