using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FaxanaduRando.Randomizer
{
    public class SpriteSetCollection
    {
        private const int Bank = 11;

        public class SpriteInstance
        {
            public byte Id { get; set; }
            public byte Position { get; set; }
            public byte? Script { get; set; }

            public int X => Position & 0x0F;
            public int Y => Position >> 4;
        }

        public class SpriteSet
        {
            public List<SpriteInstance> Sprites { get; } = new();
            public byte? EventHandler { get; set; }

            public byte[] ToBytes()
            {
                var result = new List<byte>();

                // we need to ensure we pack the sprites with scripts before sprites without
                // otherwise we cannot match entries in the two arrays, since the latter can be
                // smaller than the former
                var orderedSprites = Sprites
                    .OrderBy(sprite => !sprite.Script.HasValue)
                    .ToList();

                // serialize all sprites
                foreach (var sprite in orderedSprites)
                {
                    result.Add(sprite.Id);
                    result.Add(sprite.Position);
                }
                // delimiter before script index data
                result.Add(0xFF);
                // add script indexes for all sprites having scripts **in the same order**!
                foreach (var sprite in orderedSprites)
                {
                    if (sprite.Script.HasValue)
                        result.Add(sprite.Script.Value);
                }
                // delimiter before an optional event handler
                result.Add(0xFF);

                if (EventHandler.HasValue)
                {
                    result.Add(0x80);
                    result.Add(EventHandler.Value);
                }

                return result.ToArray();
            }
        }

        public SpriteSetCollection(byte[] content, int world)
        {
            const int zeroAddr = 0x10 + Bank * 0x4000 - 0x8000;

            int worldPtrOffset = zeroAddr + ROM.SpriteInstancePtrTable + world * 2;
            int tableAddr = BitConverter.ToUInt16(content, worldPtrOffset);
            int tableOffset = zeroAddr + tableAddr;

            int count = Util.GetPtrTableEntryCount(content, Bank, tableAddr);

            for (int i = 0; i < count; ++i)
            {
                int offset = zeroAddr + BitConverter.ToUInt16(content, tableOffset + i * 2);
                var spriteSet = new SpriteSet();

                // sprite instances for this sprite set
                while (content[offset] != 0xFF)
                {
                    spriteSet.Sprites.Add(new SpriteInstance
                    {
                        Id = content[offset++],
                        Position = content[offset++]
                    });
                }

                ++offset;

                // sprite scripts
                int spriteIndex = 0;

                // we verify that we are within the sprite count too since the original data
                // lacks an $ff-delimiter for world 1 screen 7
                while (spriteIndex < spriteSet.Sprites.Count && content[offset] != 0xFF)
                    spriteSet.Sprites[spriteIndex++].Script = content[offset++];

                if (content[offset] == 0xFF)
                    ++offset;

                // optional screen event handler
                if (content[offset] == 0x80)
                {
                    ++offset;
                    spriteSet.EventHandler = content[offset++];
                }

                Sets.Add(spriteSet);
            }
        }

        public List<SpriteSet> Sets { get; } = new();

        // repacks the ptr table for the world's sprite sets assuming
        // the ptr table starts at cpuAddr, and deduplicates on identical entries
        private byte[] ToBytes(int cpuAddr)
        {
            var result = new List<byte>(new byte[Sets.Count * 2]);
            // cache for deduplicating identical values
            var packed = new List<(byte[] Data, int Ptr)>();

            for (int i = 0; i < Sets.Count; ++i)
            {
                byte[] data = Sets[i].ToBytes();

                int index = packed.FindIndex(entry => entry.Data.SequenceEqual(data));
                int ptr;

                // can dedup
                if (index >= 0)
                {
                    ptr = packed[index].Ptr;
                }
                // cannot dedup, append new data
                else
                {
                    ptr = cpuAddr + result.Count;
                    packed.Add((data, ptr));
                    result.AddRange(data);
                }

                // write the ptr
                result[i * 2] = (byte)(ptr & 0xFF);
                result[i * 2 + 1] = (byte)(ptr >> 8);
            }

            return result.ToArray();
        }

        // outer packer, takes 8 sprite set collections - one for each world
        // and patches ROM
        public static void Repack(byte[] content, IReadOnlyList<SpriteSetCollection> collections)
        {
            if (collections.Count != 8)
                throw new ArgumentException("Expected eight sprite set collections");

            // reserve space for the world ptr table
            var result = new List<byte>(new byte[8 * 2]);

            for (int i = 0; i < collections.Count; ++i)
            {
                int ptr = ROM.SpriteInstancePtrTable + result.Count;

                result[i * 2] = (byte)(ptr & 0xFF);
                result[i * 2 + 1] = (byte)(ptr >> 8);

                result.AddRange(collections[i].ToBytes(ptr));
            }

            // make sure the packed data fits in the bank
            int capacity = 0xC000 - ROM.SpriteInstancePtrTable;

            if (result.Count > capacity)
                throw new InvalidOperationException($"Sprite data exceeds available space by {result.Count - capacity} bytes");

            result.CopyTo(content, Section.GetOffset(Bank, ROM.SpriteInstancePtrTable));
        }

#if DEBUG
        // for regression testing of the actual sprite data, regardless of how it is packed
        public void DebugDump(string filename)
        {
            using var writer = new StreamWriter(filename);

            for (int i = 0; i < Sets.Count; ++i)
            {
                var spriteSet = Sets[i];

                writer.WriteLine($"Sprite set {i} ({spriteSet.Sprites.Count} sprites)");

                foreach (var sprite in spriteSet.Sprites)
                {
                    string script = sprite.Script.HasValue
                        ? "{sprite.Script.Value}"
                        : "none";

                    writer.WriteLine(
                        $"  ID={sprite.Id} X={sprite.X} Y={sprite.Y} Script={script}");
                }

                if (spriteSet.EventHandler.HasValue)
                    writer.WriteLine($"  Event handler: {spriteSet.EventHandler.Value}");

                writer.WriteLine();
            }
        }
#endif
    }
}
