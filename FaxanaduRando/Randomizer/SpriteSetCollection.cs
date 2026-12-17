using System;
using System.Collections.Generic;
using System.IO;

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

#if DEBUG
        // for regression testing of the actual sprite data, regardless of how it is packed
        public void DebugDump(string filename)
        {
            using var writer = new StreamWriter(filename);

            for (int i = 0; i < Sets.Count; ++i)
            {
                var spriteSet = Sets[i];

                writer.WriteLine($"Sprite set ${i:X2} ({spriteSet.Sprites.Count} sprites)");

                foreach (var sprite in spriteSet.Sprites)
                {
                    string script = sprite.Script.HasValue
                        ? $"${sprite.Script.Value:X2}"
                        : "none";

                    writer.WriteLine(
                        $"  ID=${sprite.Id:X2} X=${sprite.X:X1} Y=${sprite.Y:X1} Script={script}");
                }

                if (spriteSet.EventHandler.HasValue)
                    writer.WriteLine($"  Event handler: ${spriteSet.EventHandler.Value:X2}");

                writer.WriteLine();
            }
        }
#endif
    }
}
