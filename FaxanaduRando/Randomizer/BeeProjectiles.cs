using System;
using System.Collections.Generic;
using System.Linq;

namespace FaxanaduRando.Randomizer
{
    // Draws the player's spells and the enemies' projectiles as bees (the Hornet enemy).
    // Only the graphics change, so they still move at the same speed, have the same hitbox, and
    // do the same damage as before.
    public static class BeeProjectiles
    {
        // There are 7 available tile slots in the $89-$8F range with the common sprite tiles.
        // The Hornet's wings-up frame has its own body tiles, but reusing the wings-down body
        // for both makes this fit with one tile slot to spare, at the cost of a one-pixel
        // shift that isn't noticeable in play.
        private const byte BeeTileStart = 0x89;
        private const int BeeTileCount = 6;
        private static readonly byte[] BeeFrameA = [0x89, 0x8A, 0x8B, 0x8C];
        private static readonly byte[] BeeFrameB = [0x8D, 0x8E, 0x8B, 0x8C];
        private const byte HornetPalette = 0x03;
        // a frame's first byte is (height - 1) * 16 + (width - 1) in tiles, so $11 is 2 tiles by 2
        private static readonly byte[] FrameHeader = [0x11, 0x00, 0x00, 0x08];

        private readonly struct SpellFrames
        {
            public readonly Spell.Id Id;
            public readonly byte First;
            public readonly int Count;
            // two of the spell's own frame records with room for a 2x2 frame, reused for the bee
            public readonly byte RecordA;
            public readonly byte RecordB;

            public SpellFrames(Spell.Id id, byte first, int count, byte recordA, byte recordB)
            {
                Id = id;
                First = first;
                Count = count;
                RecordA = recordA;
                RecordB = recordB;
            }
        }

        // Tilte's first two frames are a single tile each, too small to hold a bee, so its 2x2
        // frames are reused instead; Fire's second frame has garbage data in the original game,
        // but its record still has room for a 2x2 frame
        private static readonly SpellFrames[] Spells =
        [
            new(Spell.Id.Deluge, 0x95, 4, 0x95, 0x96),
            new(Spell.Id.Thunder, 0x99, 2, 0x99, 0x9A),
            new(Spell.Id.Fire, 0x9B, 2, 0x9B, 0x9C),
            new(Spell.Id.Death, 0x9D, 4, 0x9D, 0x9E),
            new(Spell.Id.Tilte, 0xA1, 4, 0xA3, 0xA4),
        ];

        // King Grieve and Ripasheiku; Nash, Ishiisu and the Execution Hood; the Evil One
        private static readonly Sprite.SpriteId[] Projectiles =
        [
            Sprite.SpriteId.Fireball,
            Sprite.SpriteId.StarProjectile,
            Sprite.SpriteId.EvilOneProjectile,
        ];

        // Charron's magic has no frames of its own and borrows Deluge's,
        // so it also looks like a bee whenever Deluge does
        private const Sprite.SpriteId CharronProjectile = Sprite.SpriteId.DelugeProjectile;

        // menu icons are drawn in the menu's colours (pink, green, white) rather than the Hornet's;
        // mapping the Hornet's colours this way gives a pink bee with white wings
        private static readonly byte[] IconColours = [0, 1, 0, 3];
        // the icon list runs weapons, armour, shields, then spells, 4 of each before the spells
        private const int FirstSpellIcon = 12;

        public static List<string> Install(byte[] content, BeeProjectileMode mode, Random random)
        {
            var spells = Spells.ToList();
            var projectiles = Projectiles.ToList();
            switch (mode)
            {
                case BeeProjectileMode.One:
                    spells = PickSome(spells, 1, random);
                    projectiles = PickSome(projectiles, 1, random);
                    break;
                case BeeProjectileMode.Some:
                    // "some" means more than one but not all: 2-4 of the 5 spells, 2 of the 3 projectiles
                    spells = PickSome(spells, random.Next(2, spells.Count), random);
                    projectiles = PickSome(projectiles, 2, random);
                    break;
                case BeeProjectileMode.OneSpellAllProjectiles:
                    spells = PickSome(spells, 1, random);
                    projectiles.Add(CharronProjectile);
                    break;
                case BeeProjectileMode.SomeSpellsAllProjectiles:
                    spells = PickSome(spells, random.Next(2, spells.Count), random);
                    projectiles.Add(CharronProjectile);
                    break;
                case BeeProjectileMode.All:
                    projectiles.Add(CharronProjectile);
                    break;
                default:
                    return [];
            }

            var hornetTiles = GetHornetTiles(content);

            int commonTiles = Section.GetOffset(8, 0x8000) + Util.GetPointer(content, Section.GetOffset(8, ROM.TilesCommonStartRef));
            for (int i = 0; i < BeeTileCount; i++)
            {
                hornetTiles[i].CopyTo(content, commonTiles + (BeeTileStart + i - 0x40) * 16);
            }

            int frameList = Section.GetOffset(7, 0x8000) + Util.GetPointer(content, Section.GetOffset(7, ROM.SpriteAppearancesPointer));
            int iconTable = Section.GetOffset(10, ROM.InventoryIconTileTable);
            int iconTiles = Section.GetOffset(10, ROM.InventoryIconTiles);
            foreach (var spell in spells)
            {
                // the spell cycles through its frames as it flies, so alternating the bee's two
                // frames makes it flap; spells already flip to face the way they're cast
                var recordA = Util.GetPointer(content, frameList + spell.RecordA * 2);
                var recordB = Util.GetPointer(content, frameList + spell.RecordB * 2);
                WriteFrame(content, Section.GetOffset(7, 0x8000) + recordA, BeeFrameA);
                WriteFrame(content, Section.GetOffset(7, 0x8000) + recordB, BeeFrameB);
                for (int f = 0; f < spell.Count; f++)
                {
                    var bytes = BitConverter.GetBytes((ushort)(f % 2 == 0 ? recordA : recordB));
                    content[frameList + (spell.First + f) * 2] = bytes[0];
                    content[frameList + (spell.First + f) * 2 + 1] = bytes[1];
                }

                // icons use background tiles, which are stored the same way as sprite tiles,
                // so the Hornet's tiles can be copied straight in
                int icon = iconTable + (FirstSpellIcon + (int)spell.Id) * 4;
                for (int i = 0; i < 4; i++)
                {
                    Recolour(hornetTiles[i], IconColours).CopyTo(content, iconTiles + content[icon + i] * 16);
                }
            }

            // each sprite has a routine that picks its next frame; the Hornet's alternates between
            // two frames and flips the picture to face the way it moves
            var drawRoutines = new Table(Section.GetOffset(14, ROM.SpriteUpdateHandlerTable), 100, 2, content);
            var firstFrames = new Table(Section.GetOffset(14, ROM.SpriteStartAnimationFrameTable), 100, 1, content);
            foreach (var projectile in projectiles)
            {
                drawRoutines.Entries[(int)projectile] = drawRoutines.Entries[(int)Sprite.SpriteId.Hornet];
                firstFrames.Entries[(int)projectile][0] = spells[0].First;
            }
            drawRoutines.AddToContent(content);
            firstFrames.AddToContent(content);

            // the game adds a per-sprite starting tile to every tile a frame names; King Grieve
            // and Ripasheiku's magic starts at tile $80, but the bee's frames name exact tiles,
            // so it must start at 0 like the other projectiles
            if (projectiles.Contains(Sprite.SpriteId.Fireball))
            {
                content[Section.GetOffset(14, ROM.Sprite_CastMagic_LDA_PPUOffset + 1)] = 0x00;
            }

            var bees = spells.Select(s => s.Id.ToString()).ToList();
            if (spells.Any(s => s.Id == Spell.Id.Deluge) && !projectiles.Contains(CharronProjectile))
            {
                projectiles.Add(CharronProjectile);
            }
            bees.AddRange(projectiles.Select(Describe));
            return bees;
        }

        private static List<T> PickSome<T>(List<T> from, int count, Random random)
        {
            var left = new List<T>(from);
            var picked = new List<T>();
            for (int i = 0; i < count; i++)
            {
                int index = random.Next(left.Count);
                picked.Add(left[index]);
                left.RemoveAt(index);
            }
            return picked;
        }

        private static string Describe(Sprite.SpriteId projectile)
        {
            return projectile switch
            {
                Sprite.SpriteId.Fireball => "King Grieve and Ripasheiku's magic",
                Sprite.SpriteId.StarProjectile => "Nash, Ishiisu and the Execution Hood's magic",
                Sprite.SpriteId.EvilOneProjectile => "the Evil One's fireballs",
                Sprite.SpriteId.DelugeProjectile => "Charron's magic",
                _ => projectile.ToString(),
            };
        }

        private static void WriteFrame(byte[] content, int offset, byte[] tiles)
        {
            FrameHeader.CopyTo(content, offset);
            for (int t = 0; t < 4; t++)
            {
                content[offset + 4 + t * 2] = tiles[t];
                content[offset + 4 + t * 2 + 1] = HornetPalette;
            }
        }

        private static byte[][] GetHornetTiles(byte[] content)
        {
            int bank = content[Section.GetOffset(15, ROM.SpriteImageBanks)];
            int bankOffset = Section.GetOffset(bank, 0x8000);
            int pointerTable = bankOffset + Util.GetPointer(content, bankOffset);
            int image = bankOffset + Util.GetPointer(content, pointerTable + (int)Sprite.SpriteId.Hornet * 2);

            var tiles = new byte[BeeTileCount][];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = content[(image + i * 16)..(image + i * 16 + 16)];
            }
            return tiles;
        }

        // each pixel's colour (0-3) is split across the tile's two 8-byte halves:
        // bit 0 in the first half and bit 1 in the second
        private static byte[] Recolour(byte[] tile, byte[] colours)
        {
            var result = new byte[16];
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    int bit = 7 - x;
                    int c = colours[((tile[y] >> bit) & 1) | (((tile[y + 8] >> bit) & 1) << 1)];
                    result[y] |= (byte)((c & 1) << bit);
                    result[y + 8] |= (byte)(((c >> 1) & 1) << bit);
                }
            }
            return result;
        }
    }
}
