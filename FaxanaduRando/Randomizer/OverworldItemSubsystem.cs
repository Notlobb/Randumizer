using System;
using System.Collections.Generic;

namespace FaxanaduRando.Randomizer
{
    public enum SpriteCategory : byte
    {
        Enemy = 0,
        Drop = 1,
        NPC = 2,
        Effect = 3,
        Trigger = 4,
        Item = 5,
        Magic = 6,
        Boss = 7
    }

    public enum ItemIcons : byte
    {
        HandDagger = 0,
        LongSword = 1,
        GiantBlade = 2,
        DragonSlayer = 3,
        LeatherArmor = 4,
        StuddedMail = 5,
        FullPlate = 6,
        BattleSuit = 7,
        SmallShield = 8,
        LargeShield = 9,
        MagicShield = 10,
        BattleHelmet = 11,
        MagicDeluge = 12,
        MagicThunder = 13,
        MagicFire = 14,
        MagicDeath = 15,
        MagicTilte = 16,
        RingOfElf = 17,
        RingOfRuby = 18,
        RingOfDworf = 19,
        DemonsRing = 20,
        KeyA = 21,
        KeyK = 22,
        KeyQ = 23,
        KeyJ = 24,
        KeyJo = 25,
        Mattock = 26,
        MagicalRod = 27,
        Crystal = 28,
        Lamp = 29,
        HourGlass = 30,
        Book = 31,
        WingBoots = 32,
        RedPotion = 33,
        BlackPotion = 34,
        Elixir = 35,
        Pendant = 36,
        BlackOnyx = 37,
        FireCrystal = 38
    }

    public enum ItemId : byte
    {
        HandDagger = 0x00,
        LongSword = 0x01,
        GiantBlade = 0x02,
        DragonSlayer = 0x03,

        LeatherArmor = 0x20,
        StuddedMail = 0x21,
        FullPlate = 0x22,
        BattleSuit = 0x23,

        SmallShield = 0x40,
        LargeShield = 0x41,
        MagicShield = 0x42,
        BattleHelmet = 0x43,

        MagicDeluge = 0x60,
        MagicThunder = 0x61,
        MagicFire = 0x62,
        MagicDeath = 0x63,
        MagicTilte = 0x64,

        RingOfElf = 0x80,
        RingOfRuby = 0x81,
        RingOfDworf = 0x82,
        DemonsRing = 0x83,
        KeyA = 0x84,
        KeyK = 0x85,
        KeyQ = 0x86,
        KeyJ = 0x87,
        KeyJo = 0x88,
        Mattock = 0x89,
        MagicalRod = 0x8a,
        Crystal = 0x8b,
        Lamp = 0x8c,
        HourGlass = 0x8d,
        Book = 0x8e,
        WingBoots = 0x8f,
        RedPotion = 0x90,
        BlackPotion = 0x91,
        Elixir = 0x92,
        Pendant = 0x93,
        BlackOnyx = 0x94,
        FireCrystal = 0x95
    }

    public enum ItemInitCondition : byte
    {
        Always,
        CanAcquire,
        NotOwned,
        Random
    }

    public enum ItemInitFailure : byte
    {
        RemoveSelf,
        RemoveAllSprites
    }

    public enum ItemRevealCondition : byte
    {
        Always,
        NoEnemies,
        NoBosses,
        NoEnemiesOrBosses
    }

    public class OverworldItem
    {
        public ItemId Item { get; }
        public ItemInitCondition InitCondition { get; }
        public ItemInitFailure InitFailure { get; }
        public ItemRevealCondition RevealCondition { get; }

        public OverworldItem(ItemId item,
            ItemInitCondition initCondition,
            ItemInitFailure initFailure,
            ItemRevealCondition revealCondition)
        {
            Item = item;
            InitCondition = initCondition;
            InitFailure = initFailure;
            RevealCondition = revealCondition;
        }
    }

    public static class OverworldItemSubsystem
    {
        private const int SpriteCount = 101;
        private const int ItemChrBank = 10;
        private const int ItemAnimationFrame = 16;
        // sprite sub-pal 0 is closest to bg-pal used to draw the icons (in vanilla at least)
        private const int ItemAnimationSubPalette = 0;
        private const byte PickupSoundIndex = 8;
        private const byte ErrorSoundIndex = 13;
        private const ushort SpriteBehaviorOverrideIndex = 5;
        private const int ChrTileSize = 16;
        private const int ItemTileCount = 4;
        private const int ItemChrSize = ChrTileSize * ItemTileCount;

        // graphics which we leave alone - no copying from bg CHR to sprite CHR
        // typically items that are already overworld items in the original game
        // note that this will not prevent you from overriding the gfx with **another** item
        // as it considers the combination of sprite id AND item id
        private static readonly Dictionary<Sprite.SpriteId, ItemId> VanillaItemGraphics = new()
            {
                { Sprite.SpriteId.Dragonslayer, ItemId.DragonSlayer },
                { Sprite.SpriteId.Battlesuit, ItemId.BattleSuit },
                { Sprite.SpriteId.Battlehelmet, ItemId.BattleHelmet },
                { Sprite.SpriteId.Poison, ItemId.BlackPotion },
                { Sprite.SpriteId.Poison2, ItemId.BlackPotion },
                { Sprite.SpriteId.MattockOrRingRuby, ItemId.Mattock },
                { Sprite.SpriteId.MattockBossLocked, ItemId.Mattock },
                { Sprite.SpriteId.Rod, ItemId.MagicalRod },
                { Sprite.SpriteId.Wingboots, ItemId.WingBoots },
                { Sprite.SpriteId.WingbootsBossLocked, ItemId.WingBoots },
                { Sprite.SpriteId.Hourglass, ItemId.HourGlass },
                { Sprite.SpriteId.RedPotion, ItemId.RedPotion },
                { Sprite.SpriteId.Elixir, ItemId.Elixir },
                { Sprite.SpriteId.Pendant, ItemId.Pendant },
                { Sprite.SpriteId.BlackOnyx, ItemId.BlackOnyx }
            };

        private static readonly Dictionary<ItemId, ItemIcons> ItemIconMap = new Dictionary<ItemId, ItemIcons>
        {
            { ItemId.HandDagger, ItemIcons.HandDagger },
            { ItemId.LongSword, ItemIcons.LongSword },
            { ItemId.GiantBlade, ItemIcons.GiantBlade },
            { ItemId.DragonSlayer, ItemIcons.DragonSlayer },

            { ItemId.LeatherArmor, ItemIcons.LeatherArmor },
            { ItemId.StuddedMail, ItemIcons.StuddedMail },
            { ItemId.FullPlate, ItemIcons.FullPlate },
            { ItemId.BattleSuit, ItemIcons.BattleSuit },

            { ItemId.SmallShield, ItemIcons.SmallShield },
            { ItemId.LargeShield, ItemIcons.LargeShield },
            { ItemId.MagicShield, ItemIcons.MagicShield },
            { ItemId.BattleHelmet, ItemIcons.BattleHelmet },

            { ItemId.MagicDeluge, ItemIcons.MagicDeluge },
            { ItemId.MagicThunder, ItemIcons.MagicThunder },
            { ItemId.MagicFire, ItemIcons.MagicFire },
            { ItemId.MagicDeath, ItemIcons.MagicDeath },
            { ItemId.MagicTilte, ItemIcons.MagicTilte },

            { ItemId.RingOfElf, ItemIcons.RingOfElf },
            { ItemId.RingOfRuby, ItemIcons.RingOfRuby },
            { ItemId.RingOfDworf, ItemIcons.RingOfDworf },
            { ItemId.DemonsRing, ItemIcons.DemonsRing },
            { ItemId.KeyA, ItemIcons.KeyA },
            { ItemId.KeyK, ItemIcons.KeyK },
            { ItemId.KeyQ, ItemIcons.KeyQ },
            { ItemId.KeyJ, ItemIcons.KeyJ },
            { ItemId.KeyJo, ItemIcons.KeyJo },
            { ItemId.Mattock, ItemIcons.Mattock },
            { ItemId.MagicalRod, ItemIcons.MagicalRod },
            { ItemId.Crystal, ItemIcons.Crystal },
            { ItemId.Lamp, ItemIcons.Lamp },
            { ItemId.HourGlass, ItemIcons.HourGlass },
            { ItemId.Book, ItemIcons.Book },
            { ItemId.WingBoots, ItemIcons.WingBoots },
            { ItemId.RedPotion, ItemIcons.RedPotion },
            { ItemId.BlackPotion, ItemIcons.BlackPotion },
            { ItemId.Elixir, ItemIcons.Elixir },
            { ItemId.Pendant, ItemIcons.Pendant },
            { ItemId.BlackOnyx, ItemIcons.BlackOnyx },
            { ItemId.FireCrystal, ItemIcons.FireCrystal }
        };

        public static void Apply(byte[] content, BankAddressAllocator allocator,
            IReadOnlyDictionary<Sprite.SpriteId, OverworldItem> spriteToItem,
            bool swapPaletteIndices = false)
        {
            if (spriteToItem.Count == 0)
                return;

            PatchGraphics(content, allocator, spriteToItem, swapPaletteIndices);
            InstallItemAnimationFrame(content, allocator, ItemAnimationFrame, ItemAnimationSubPalette);
            PatchSpriteMetadata(content, spriteToItem);

            var (giveItemAddr, canAcquireAddr, notOwnedAddr) = InstallDynamicHackGiveItem(content, allocator);
            var tables = InstallDynamicHackItemPickup(content, allocator, spriteToItem, giveItemAddr);

            InstallDynamicHackItemBehavior(content, allocator, canAcquireAddr, notOwnedAddr, tables);
            PatchSpriteBehavior(content, allocator, spriteToItem);
        }

        // given an item, get its four background-chr tiles in order
        // top left, top right, bottom left, bottom right
        private static byte[] GetItemChr(byte[] content, ItemId itemId)
        {
            var icon = ItemIconMap[itemId];

            int chrOffset = Section.GetOffset(ItemChrBank, ROM.InventoryIconTiles);
            int tilemapOffset = Section.GetOffset(ItemChrBank, ROM.InventoryIconTileTable) + (int)icon * ItemTileCount;

            byte[] result = new byte[ItemChrSize];

            for (int i = 0; i < ItemTileCount; i++)
            {
                int tileIndex = content[tilemapOffset + i];

                Array.Copy(content, chrOffset + tileIndex * ChrTileSize,
                    result, i * ChrTileSize, ChrTileSize);
            }

            return result;
        }

        // takes a sprite ID and updates its sprite chr data
        // allocates new data if the old chr count < 4 or chr is shared with another sprite
        // swapPaletteIndices exchanges pixel color indices 1 and 2 (which MIGHT look better)
        private static void PatchGraphics(byte[] content, BankAddressAllocator allocator,
            IReadOnlyDictionary<Sprite.SpriteId, OverworldItem> spriteToItem,
            bool swapPaletteIndices)
        {
            int cutoff = GetSpriteChrCutoff(content);

            var tilesTable = new Table(Section.GetOffset(15, ROM.SpritesChrTileCountTable),
                SpriteCount, 1, content);

            // count references to each chr data location before modifying anything.
            var chrReferences = new Dictionary<int, int>();

            for (int i = 0; i < SpriteCount; i++)
            {
                var (bank, pointerOffset) =
                    GetSpriteChrLocation(content, (Sprite.SpriteId)i, cutoff);

                int bankOffset = Section.GetOffset(bank, 0x8000, 0x8000);
                int chrOffset = bankOffset + Util.GetPointer(content, pointerOffset);

                chrReferences.TryGetValue(chrOffset, out int count);
                chrReferences[chrOffset] = count + 1;
            }

            // collect surplus chr storage from sprites whose graphics
            // will be replaced and whose CHR data is not shared
            var freeChrSlots = new Dictionary<int, Queue<int>>();

            foreach (var entry in spriteToItem)
            {
                if (HasVanillaItemGraphics(entry.Key, entry.Value.Item))
                    continue;

                int tileCount = tilesTable.Entries[(int)entry.Key][0];

                if (tileCount < 2 * ItemTileCount)
                    continue;

                var (bank, pointerOffset) = GetSpriteChrLocation(content, entry.Key, cutoff);

                // calc bank-relative offsets
                int bankOffset = Section.GetOffset(bank, 0x8000, 0x8000);
                int relativeAddress = Util.GetPointer(content, pointerOffset);
                int chrOffset = bankOffset + relativeAddress;

                if (chrReferences[chrOffset] > 1)
                    continue;

                if (!freeChrSlots.TryGetValue(bank, out var slots))
                {
                    slots = new Queue<int>();
                    freeChrSlots.Add(bank, slots);
                }

                // reserve the first four tiles for the original sprite
                for (int tile = ItemTileCount;
                    tile + ItemTileCount <= tileCount;
                    tile += ItemTileCount)
                {
                    slots.Enqueue(relativeAddress + tile * 16);
                }
            }

            foreach (var entry in spriteToItem)
            {
                if (HasVanillaItemGraphics(entry.Key, entry.Value.Item))
                    continue;

                int id = (int)entry.Key;

                var (bank, pointerOffset) =
                    GetSpriteChrLocation(content, entry.Key, cutoff);

                int bankOffset = Section.GetOffset(bank, 0x8000, 0x8000);
                int chrOffset = bankOffset + Util.GetPointer(content, pointerOffset);

                byte[] chr = GetItemChr(content, entry.Value.Item);

                // optional: swap palette indices 1 and 2 by exchanging the chr bitplanes
                if (swapPaletteIndices)
                {
                    for (int tile = 0; tile < ItemChrSize; tile += 16)
                    {
                        for (int i = 0; i < 8; i++)
                            (chr[tile + i], chr[tile + i + 8]) =
                                (chr[tile + i + 8], chr[tile + i]);
                    }
                }

                // allocate new storage if the original CHR data is too small or shared with another sprite
                // NOTE: ptrs in bank 6, 7 and 8 are all bank relative
                if (tilesTable.Entries[id][0] < ItemTileCount || chrReferences[chrOffset] > 1)
                {
                    int relativeAddress;

                    // reuse surplus CHR storage before allocating new space
                    if (freeChrSlots.TryGetValue(bank, out var slots) && slots.Count > 0)
                    {
                        relativeAddress = slots.Dequeue();
                    }
                    else
                    {
                        ushort address = allocator.GetAddress(bank);
                        allocator.SetAddress(bank, address + ItemChrSize);

                        relativeAddress = address - 0x8000;
                    }

                    chrOffset = bankOffset + relativeAddress;

                    content[pointerOffset] = (byte)(relativeAddress & 0xff);
                    content[pointerOffset + 1] = (byte)(relativeAddress >> 8);
                }

                Array.Copy(chr, 0, content, chrOffset, ItemChrSize);

                tilesTable.Entries[id][0] = ItemTileCount;
            }

            tilesTable.AddToContent(content);
        }

        // installs a shared animation frame we can use for all items
        private static void InstallItemAnimationFrame(byte[] content, BankAddressAllocator allocator,
            int frameIdx, byte sub_palette)
        {
            const int bank = 7;

            byte[] frame = {
                0x11,               // 2x2 tiles
                0x00,               // X offset
                0x00,               // Y offset
                0x08,               // Flip anchor X
                0x00, sub_palette,  // Top left
                0x01, sub_palette,  // Top right
                0x02, sub_palette,  // Bottom left
                0x03, sub_palette   // Bottom right
            };

            int bankOffset = Section.GetOffset(bank, 0x8000);
            int tableOffset = bankOffset + Util.GetPointer(content,
                Section.GetOffset(bank, ROM.SpriteAppearancesPointer));

            int pointerOffset = tableOffset + frameIdx * 2;

            // allocate space for the new animation frame
            ushort address = allocator.GetAddress(bank);
            allocator.SetAddress(bank, address + frame.Length);
            // make bank-relative
            int relativeAddress = address - 0x8000;

            // write the animation frame
            Array.Copy(frame, 0, content, bankOffset + relativeAddress, frame.Length);

            // redirect the bank relative animation frame ptr
            content[pointerOffset] = (byte)(relativeAddress & 0xff);
            content[pointerOffset + 1] = (byte)(relativeAddress >> 8);
        }

        private static void PatchSpriteMetadata(byte[] content,
            IReadOnlyDictionary<Sprite.SpriteId, OverworldItem> spriteToItem)
        {
            var spriteTypeTable = new Table(Section.GetOffset(14, ROM.SpriteCategoryTable), SpriteCount, 1, content);
            var phaseIndexTable = new Table(Section.GetOffset(14, ROM.SpriteStartAnimationFrameTable), SpriteCount, 1, content);
            var sizeTable = new Table(Section.GetOffset(14, ROM.SpriteHitBoxTable), SpriteCount, 1, content);
            var updateHandlerTable = new Table(Section.GetOffset(14, ROM.SpriteUpdateHandlerTable), SpriteCount, 2, content);

            // use the Glove's single-frame update handler for all our items
            var updateHandler = updateHandlerTable.Entries[(int)Sprite.SpriteId.Glove];

            foreach (var entry in spriteToItem)
            {
                int id = (int)entry.Key;
                if (!HasVanillaItemGraphics(entry.Key, entry.Value.Item))
                {
                    phaseIndexTable.Entries[id][0] = ItemAnimationFrame;
                    updateHandlerTable.Entries[id] = updateHandler;
                }
                spriteTypeTable.Entries[id][0] = (byte)SpriteCategory.Item;
                sizeTable.Entries[id][0] = 0; // hitbox type 0: 15x15 px; though this probably does not matter for items


                // set a 16x16 interaction box with no offset
                int boxOffset = Section.GetOffset(14, ROM.SpriteInteractionBoxTable + id * 4);
                content[boxOffset] = 0;
                content[boxOffset + 1] = 0;
                content[boxOffset + 2] = 16;
                content[boxOffset + 3] = 16;
            }

            spriteTypeTable.AddToContent(content);
            phaseIndexTable.AddToContent(content);
            sizeTable.AddToContent(content);
            updateHandlerTable.AddToContent(content);
        }

        private static (ushort LookupAddr, ushort InitConditionAddr,
            ushort InitFailureAddr, ushort RevealConditionAddr)
            InstallDynamicHackItemPickup(byte[] content, BankAddressAllocator allocator,
            IReadOnlyDictionary<Sprite.SpriteId, OverworldItem> spriteToItem, ushort giveItemAddr)
        {
            ushort address = allocator.GetAddress(14);

            var code = new Section();

            // collision handler when touching items
            code.Label("TouchItem");
            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR("LookupItem");
            code.CMP_imm(0xff);
            code.BNE("@custom");

            // not custom item - continue with vanilla logic
            code.LDX_abs(RAM.RoomSpriteIndex);
            code.JMP(ROM.Player_HandleTouchItem);

            // custom item - give item with custom logic and continue from vanilla clear-sprite code
            code.Label("@custom");
            code.JSR(ROM.MMC1_LoadBankAndJump);
            code.Db(12);
            code.Dw((ushort)(giveItemAddr - 1));
            code.JMP(ROM.Player_HandleTouchItem_ClearSprite);

            // sprite IDs, terminated by $ff.
            code.Label("SpriteTable");
            foreach (var entry in spriteToItem)
                code.Db((byte)entry.Key);
            code.Db(0xff);

            // item IDs, in the same order
            code.Label("ItemTable");
            foreach (var entry in spriteToItem)
                code.Db((byte)entry.Value.Item);

            // init conditions, in the same order
            code.Label("InitConditionTable");
            foreach (var entry in spriteToItem)
                code.Db((byte)entry.Value.InitCondition);

            // init failure actions, in the same order
            code.Label("InitFailureTable");
            foreach (var entry in spriteToItem)
                code.Db((byte)entry.Value.InitFailure);

            // continuous check conditions, in the same order
            code.Label("RevealConditionTable");
            foreach (var entry in spriteToItem)
                code.Db((byte)entry.Value.RevealCondition);

            // A = sprite ID
            // Returns A = item ID ($ff if not found)
            // X = index into the tables
            code.Label("LookupItem");
            code.LDX_imm(0);

            code.Label("@lookup");
            code.LDY_abs_x(code.GetLabelAddress("SpriteTable", address));
            code.BMI("@notFound");

            code.CMP_abs_x(code.GetLabelAddress("SpriteTable", address));
            code.BEQ("@found");

            code.INX();
            code.JMP("@lookup");

            code.Label("@notFound");
            code.LDA_imm(0xff);
            code.RTS();

            code.Label("@found");
            code.LDA_abs_x("ItemTable");
            code.RTS();

            // retain the table addresses for the aggregate sprite behavior logic later
            var result = (
                code.GetLabelAddress("LookupItem", address),
                code.GetLabelAddress("InitConditionTable", address),
                code.GetLabelAddress("InitFailureTable", address),
                code.GetLabelAddress("RevealConditionTable", address)
                );

            // install code and data
            allocator.SetAddress(14, address + code.Size());
            code.FlushToContent(content, 14, address);

            // redirect collision handler jump table entry 5 (item touch) to our custom code
            var patch = new Section();
            patch.Dw((ushort)(address - 1));
            patch.AddToContent(content,
                Section.GetOffset(14, ROM.SpriteCollisionHandlerJumpTable + (byte)SpriteCategory.Item * 2));

            return result;
        }

        // A = item ID
        // attempts to give the item using vanilla shop restrictions
        // plays a pickup sound on success, an error sound on failure
        // installed in bank 12 to reuse vanilla shop and inventory routines
        // return the give-item address since it will be used by the custom item pickup-code later
        // return the can-acquire address since it can be used by the custom sprite behavior later
        private static (ushort GiveItemAddr, ushort CanAcquireAddr, ushort NotOwnedAddr)
            InstallDynamicHackGiveItem(byte[] content, BankAddressAllocator allocator)
        {
            ushort address = allocator.GetAddress(12);

            var code = new Section();

            // give the item if acquisition is allowed
            code.JSR("CanAcquire");
            code.BCS("@error");

            code.JSR(ROM.AddToInventory);
            code.LDA_imm(PickupSoundIndex);
            code.JMP(ROM.Sound_PlayEffect);

            code.Label("@error");
            code.LDA_imm(ErrorSoundIndex);
            code.JMP(ROM.Sound_PlayEffect);

            // A = item ID
            // preserves A
            // carry clear = allowed, carry set = denied
            code.Label("CanAcquire");

            // ownership check
            code.PHA();
            code.ORA_imm(0x00);
            code.JSR(ROM.Shop_CheckItemOwnership);
            code.PLA();
            code.BCS("@denied");

            // special items bypass inventory capacity checks
            code.LDX_imm(0x07);

            code.Label("@special_loop");
            code.CMP_abs_x(ROM.Item_SpecialIdTable);
            code.BEQ("@allowed");
            code.DEX();
            code.BPL("@special_loop");

            // inventory capacity check
            code.PHA();
            code.JSR(ROM.Item_DecodeCategory);
            code.TAX();
            code.LDA_abs_x(RAM.InventoryCounts);
            code.CMP_abs_x(ROM.InventoryCapacities);
            code.BEQ("@full");
            code.PLA();

            // also return the result in Y since carry does not survive a bank switch
            code.Label("@allowed");
            code.LDY_imm(0);
            code.CLC();
            code.RTS();

            code.Label("@full");
            code.PLA();

            code.Label("@denied");
            code.LDY_imm(1);
            code.SEC();
            code.RTS();

            // A = item ID
            // Y = 0 if not owned, 1 if owned
            // this routine is only used by the custom behavior
            code.Label("NotOwned");
            code.JSR(ROM.Player_LacksItem);
            code.LDY_imm(0);
            code.BCS("@notOwned");
            code.INY();
            code.Label("@notOwned");
            code.RTS();

            ushort canAcquireAddr = code.GetLabelAddress("CanAcquire", address);
            ushort notOwnedAddr = code.GetLabelAddress("NotOwned", address);

            allocator.SetAddress(12, address + code.Size());
            code.FlushToContent(content, 12, address);

            return (address, canAcquireAddr, notOwnedAddr);
        }

        private static void InstallDynamicHackItemBehavior(byte[] content, BankAddressAllocator allocator,
            ushort canAcquireAddr, ushort notOwnedAddr,
            (ushort LookupAddr, ushort InitConditionAddr, ushort InitFailureAddr, ushort RevealConditionAddr) tables)
        {
            ushort address = allocator.GetAddress(14);

            var code = new Section();
            code.JSR(ROM.Sprite_IsBehaviorPendingReady);
            code.BNE("@continuous");

            // INIT CHECK - START

            // look up the item's configuration
            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR(tables.LookupAddr);
            code.LDA_abs_x(tables.InitConditionAddr);

            // restore current sprite slot
            code.LDX_abs(RAM.RoomSpriteIndex);

            // check init condition
            code.CMP_imm((byte)ItemInitCondition.Random);
            code.BEQ("@initRandom");
            code.CMP_imm((byte)ItemInitCondition.CanAcquire);
            code.BEQ("@initCanAcquire");
            code.CMP_imm((byte)ItemInitCondition.NotOwned);
            code.BEQ("@initNotOwned");
            // default: always show
            code.JMP("@initSuccess");

            // vanilla visit-based condition (every 4th visit)
            code.Label("@initRandom");
            code.JSR(ROM.Screen_Is3Of4Visits);
            code.BCC("@initSuccess");

            // init failed
            code.JMP("@initFailure");

            code.Label("@initCanAcquire");

            // look up the item ID again
            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR(tables.LookupAddr);

            // check whether the player can acquire the item
            code.JSR(ROM.MMC1_LoadBankAndJump);
            code.Db(12);
            code.Dw((ushort)(canAcquireAddr - 1));

            // restore the current sprite slot
            code.LDX_abs(RAM.RoomSpriteIndex);

            // Y contains the result of the acquisition check
            code.CPY_imm(0);
            code.BEQ("@initSuccess");
            code.JMP("@initFailure");

            code.Label("@initNotOwned");

            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR(tables.LookupAddr);

            code.JSR(ROM.MMC1_LoadBankAndJump);
            code.Db(12);
            code.Dw((ushort)(notOwnedAddr - 1));

            code.LDX_abs(RAM.RoomSpriteIndex);
            code.CPY_imm(0);
            code.BEQ("@initSuccess");
            code.JMP("@initFailure");

            // init ok - start continuous check
            code.Label("@initSuccess");
            code.JSR(ROM.Sprites_MaybeResetPhaseAndEnable);

            // CONTINUOUS CHECK - BEGIN

            // look up the reveal condition
            code.Label("@continuous");
            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR(tables.LookupAddr);
            code.LDA_abs_x(tables.RevealConditionAddr);

            // restore current sprite slot
            code.LDX_abs(RAM.RoomSpriteIndex);

            code.CMP_imm((byte)ItemRevealCondition.NoEnemies);
            code.BEQ("@noEnemies");
            code.CMP_imm((byte)ItemRevealCondition.NoBosses);
            code.BEQ("@noBosses");
            code.CMP_imm((byte)ItemRevealCondition.NoEnemiesOrBosses);
            code.BEQ("@noEnemiesOrBosses");

            // default: unconditional visibility
            code.JMP(ROM.Sprite_SetVisible);

            code.Label("@noEnemies");
            code.JSR(ROM.Sprites_HasAnyEnemyOnScreen);
            code.BCS("@hide");
            code.JMP(ROM.Sprite_SetVisible);

            code.Label("@noEnemiesOrBosses");
            code.JSR(ROM.Sprites_HasAnyEnemyOnScreen);
            code.BCS("@hide");

            // fall through to the boss check
            code.Label("@noBosses");
            code.JSR("HasAnyBoss");
            code.BCS("@hide");
            code.JMP(ROM.Sprite_SetVisible);

            code.Label("@hide");
            code.JMP(ROM.Sprites_HideSprite);

            // INIT FAILED - START

            // initialization failed - look up the configured failure action
            code.Label("@initFailure");
            code.LDA_abs_x(RAM.SpritesOnScreen);
            code.JSR(tables.LookupAddr);
            code.LDA_abs_x(tables.InitFailureAddr);

            // restore current sprite slot
            code.LDX_abs(RAM.RoomSpriteIndex);

            code.CMP_imm((byte)ItemInitFailure.RemoveAllSprites);
            code.BEQ("@removeAllSprites");
            code.JMP(ROM.Sprite_Remove);

            // clear all sprite slots ourselves, since the randumizer
            // may override the vanilla routine
            code.Label("@removeAllSprites");
            code.LDY_imm(7);
            code.LDA_imm(0xff); // vanilla does this inside the loop, so we're faster anyway :)

            code.Label("@clearSpriteLoop");
            code.STA_abs_y(RAM.SpritesOnScreen);
            code.DEY();
            code.BPL("@clearSpriteLoop");
            code.RTS();

            // helper to check for any bosses on screen
            // carry set if any boss is present
            // restores X to the current sprite slot
            // basically the same as ROM.Sprites_HasAnyEnemyOnScreen
            // but for sprite type 7 instead of 0
            code.Label("HasAnyBoss");
            code.LDY_imm(7);

            code.Label("@bossLoop");
            code.LDA_abs_y(RAM.SpritesOnScreen);
            code.CMP_imm(0xff);
            code.BEQ("@nextBoss");

            code.TAX();
            code.LDA_abs_x(ROM.SpriteCategoryTable);
            code.CMP_imm((byte)SpriteCategory.Boss);
            code.BEQ("@bossFound");

            code.Label("@nextBoss");
            code.DEY();
            code.BPL("@bossLoop");

            code.LDX_abs(RAM.RoomSpriteIndex);
            code.CLC();
            code.RTS();

            code.Label("@bossFound");
            code.LDX_abs(RAM.RoomSpriteIndex);
            code.SEC();
            code.RTS();

            allocator.SetAddress(14, address + code.Size());
            code.FlushToContent(content, 14, address);

            // redirect unused behavior entry to our shared item behavior
            var patch = new Section();
            patch.Dw((ushort)(address - 1));
            patch.AddToContent(content, Section.GetOffset(14,
                ROM.SpriteBehaviorJumpTable + SpriteBehaviorOverrideIndex * 2));
        }

        private static void PatchSpriteBehavior(byte[] content, BankAddressAllocator allocator,
            IReadOnlyDictionary<Sprite.SpriteId, OverworldItem> spriteToItem)
        {
            ushort address = allocator.GetAddress(14);

            var script = new Section();

            script.Db(0x00); // SPRITE_OP_SWITCH_BEHAVIOR
            script.Db((byte)SpriteBehaviorOverrideIndex); // custom item behavior
            script.Db(0x00); // behavior argument
            script.Db(0xff); // SPRITE_OP_END_SCRIPT

            allocator.SetAddress(14, address + script.Size());
            script.FlushToContent(content, 14, address);

            // redirect behavior script pointers for all custom item sprites
            foreach (var entry in spriteToItem)
            {
                var patch = new Section();
                patch.Dw(address);
                patch.AddToContent(content, Section.GetOffset(14,
                    ROM.SpriteBehaviorScriptTable + (int)entry.Key * 2));
            }
        }

        // get the bank and ROM offset of the chr data ptr for a given sprite ID
        private static (int Bank, int PointerOffset) GetSpriteChrLocation(byte[] content,
            Sprite.SpriteId spriteId, int cutoff)
        {
            int id = (int)spriteId;
            int bank = id < cutoff ? 6 : 7;
            int index = id < cutoff ? id : id - cutoff;

            int bankOffset = Section.GetOffset(bank, 0x8000);
            int tableOffset = bankOffset + Util.GetPointer(content, bankOffset);

            return (bank, tableOffset + index * 2);
        }

        // sprite chr are split between banks 6 and 7, depending on a sprite index cutoff
        // there are 3 references to the cutoff, which all must agree
        private static int GetSpriteChrCutoff(byte[] content)
        {
            int cutoff = content[Section.GetOffset(15, ROM.SpriteChrBankSplit)];

            if (cutoff != content[Section.GetOffset(15, ROM.SpriteUpload_SpriteBankSplit)] ||
                cutoff != content[Section.GetOffset(15, ROM.SpriteUpload_SpriteBankSubtract)])
            {
                throw new InvalidOperationException("Sprite CHR cutoff values disagree");
            }

            return cutoff;
        }

        private static bool HasVanillaItemGraphics(Sprite.SpriteId spriteId, ItemId itemId)
        {
            return VanillaItemGraphics.TryGetValue(spriteId, out var vanillaItem) && vanillaItem == itemId;
        }

    }

}
