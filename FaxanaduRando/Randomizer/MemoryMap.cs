namespace FaxanaduRando.Randomizer
{
    internal static class RAM
    {
        // zero page RAM
        public const byte ZP_Temp_00 = 0x00;
        public const byte ZP_Temp_01 = 0x01;
        public const byte ZP_Temp_02 = 0x02;
        public const byte ZP_Temp_03 = 0x03;
        public const byte ZP_Joy1_ChangedButtonMask = 0x19;
        public const byte ZP_CurrentWorld = 0x24;
        public const byte ZP_CurrentScreen = 0x63;
        public const byte ZP_DoorBlockPos = 0x6a;
        public const byte ZP_Player_Flags = 0xa4;
        public const byte ZP_Player_MoveAcceleration_U = 0xaa;
        public const byte ZP_Music_Current = 0xfa;

        // main RAM
        public const ushort CurrentROMBank = 0x0100;
        public const ushort ExtendedFlags = 0x0101;
        public const ushort MessageID = 0x0213;
        public const ushort TextBox_PlayTextSound = 0x212;
        public const ushort TextBox_Timer = 0x021d;
        public const ushort UIStringCount = 0x021F;
        public const ushort UIDataArray = 0x0220;
        public const ushort ShopItemCostsLo = 0x0228;
        public const ushort Textbox_TitleCharOffset = 0x021C;
        public const ushort SpritesOnScreen = 0x02CC;
        public const ushort SpriteChrTileBase = 0x032C;
        public const ushort RoomSpriteIndex = 0x0378;
        public const ushort RoomSpriteEntity = 0x038B;
        public const ushort XPLowByte = 0x0390;
        public const ushort GoldLowByte = 0x0392;
        public const ushort GoldMiddleByte = 0x0393;
        public const ushort PlayerMana = 0x039A;
        public const ushort InventoryWeapons = 0x039D;
        public const ushort EquippedWeapon = 0x03BD;
        public const ushort EquippedShield = 0x03BF;
        public const ushort SelectedItem = 0x03C1;
        public const ushort InventoryCounts = 0x03C2;
        public const ushort Inventory_WeaponsCount = InventoryCounts;
        public const ushort Inventory_ArmorsCount = 0x03C3;
        public const ushort Inventory_ShieldsCount = 0x03C4;
        public const ushort Inventory_MagicsCount = 0x03C5;
        public const ushort Inventory_ItemsCount = 0x03C6;
        public const ushort World_DefaultMusic = 0x03D1;
        public const ushort DurationOintment = 0x0427;
        public const ushort CurrentDoor_KeyRequirement = 0x042b;
        public const ushort SpecialItems = 0x042c;
        public const ushort QuestFlags = 0x042d;
        public const ushort CurrentStage = 0x0435;
        public const ushort PlayerTitle = 0x0437;
        public const ushort PlayerIsDead = 0x0438;
        public const ushort SpawnPoint = 0x0439;
        public const ushort PendingTitle = 0x04ED;
        public const ushort StartScreenSelection = 0x0687; // 0=START, 1=CONTINUE
        public const ushort SpriteOAM = 0x0700;

        // unused vanilla RAM, accessed through the $1800-$1FFF mirror
        public const ushort PendingStage = 0x1ffe;          // mirrors 0x07fe
        public const ushort StageChangePending = 0x1fff;    // mirrors 0x07ff
    }

    internal static class PPU
    {
        public const ushort PPU_ADDR = 0x2006;
        public const ushort PPU_DATA = 0x2007;
    }

    internal static class ROM
    {
        // bank 6 vanilla data addresses
        public const ushort Bank6FreeSpaceStart = 0xBE32;

        // bank 7 vanilla data addresses
        public const ushort SpriteAppearancesPointer = 0x8006;
        public const ushort Bank7FreeSpaceStart = 0xB563;

        // bank 8 vanilla data addresses
        public const ushort TilesCommonStartRef = 0x8008;

        // bank 10 vanilla data addresses
        public const ushort InventoryIconTiles = 0x8500;
        public const ushort InventoryIconTileTable = 0xB4A0;

        // bank 11 data: the 16-byte sprite palette used on outside screens
        // (4 sub-palettes; enemies are drawn with sub-palettes 2 and 3)
        public const ushort PaletteSpritesOutside = 0x81C0;
        // the 16-byte sprite palette used inside buildings, laid out the same way
        public const ushort PaletteSpritesInside = 0x81D0;
        public const ushort SpriteInstancePtrTable = 0x8210;

        // bank 12 vanilla code addresses (hook sites and callable routines)
        public const ushort Scripts_Begin = 0x8242;
        public const ushort Scripts_InvokeNextAction = 0x826E;
        public const ushort ScriptActionShowMessage_JSR_MsgLoad = 0x82DC;
        public const ushort ScriptActionSetSpawnPoint_CMP_Current = 0x8394;
        public const ushort Shop_CheckItemOwnership = 0x8488;
        public const ushort InventoryCapacities = 0x847D;
        public const ushort Item_SpecialIdTable = 0x9ADD;
        public const ushort AddToInventory = 0x9AF7;
        public const ushort ShowSellMenu_LDX_StringCount = 0x8696;
        public const ushort ShowSellMenu_STA_CostHi = 0x86A9;
        public const ushort ShowSellMenu_JSR_FindSellMenuEntry = 0x8691;
        public const ushort FindSellMenuEntry = 0x8704;
        public const ushort FindSellMenuEntry_TAX = 0x8716;
        public const ushort ScriptActionShowMantra = 0x8737;
        public const ushort PlayerMenu_HandleInventoryMenuInput_CMP_WorldNo = 0x8B87;
        public const ushort Player_LacksItem = 0x8CF7;
        public const ushort MantraLoad = 0x95E9;
        public const ushort StringTitleScreenCopyright = 0x9DCC;
        public const ushort StringTitleLicensedTerminator = 0x9E0D;
        public const ushort StartScreen_Draw = 0x9E21;
        public const ushort StartScreen_Draw_JSR_PPU_WriteTilesFromCHRRAM = 0x9E80;
        public const ushort StartScreen_DefaultSelection = 0x9EBC;
        public const ushort StartScreen_InputSelect = 0x9F4A;
        public const ushort TitleScreenMusicIndex = 0x9F3E;
        public const ushort ScriptVictimBarCheckRankOperand = 0xA254;
        public const ushort SceneIntroChrHi = 0xA72A;
        public const ushort SceneOutroChrHi = 0xA72B;
        public const ushort SceneIntroPaletteLo = 0xA72C;
        public const ushort SceneOutroPaletteLo = 0xA72D;
        public const ushort IntroScreenMusicIndex = 0xA7A8;
        public const ushort OutroScreenMusicIndex = 0xA93E;
        // bank 12 free space address used for hack injection
        public const ushort HackBank12Start = 0xAD90;

        // bank 14 vanilla code addresses (hook sites and callable routines)
        public const ushort SpriteUpdateHandlerTable = 0x8087;
        public const ushort HitEnemyWithMagic_CalcDefense = 0x81CF;
        public const ushort HitEnemyWithMagic_CalcDefense_TempLo = 0x81D2;
        public const ushort HitEnemyWithMagic_ReduceEnemyHP = 0x81FD;
        public const ushort Player_CheckShieldHitByMagic = 0x877C;
        public const ushort Player_HandleHitByMagic_LSR_A = 0x87E8;
        public const ushort PendantCheckOffset = 0x8879;
        public const ushort GloveAddStrengthTable = 0x88C7;
        public const ushort Player_HandleTouchItem = 0x88FB;
        public const ushort Player_HandleTouchItem_ClearSprite = 0x8901;
        public const ushort SpriteCollisionHandlerJumpTable = 0x8958;
        public const ushort ArmorDefMultTable = 0x8AD8;
        public const ushort Sprite_CheckHitByCastMagic_LDA_HitWidth = 0x8AFF;
        public const ushort Sprite_CheckHitByCastMagic_STA_Temp01 = 0x8B02;
        public const ushort MagicHitWidthTable = 0x8B73;
        public const ushort SpriteStartAnimationFrameTable = 0x8C9F;
        public const ushort SpriteBehaviorShadowEura_MusicIndex = 0xA004;
        public const ushort Sprite_CastMagic_LDA_PPUOffset = 0xA114;
        public const ushort SpriteBehavior_BattleSuit_CheckForBosses = 0xA379;
        public const ushort SpriteBehavior_BattleHelmet_CheckForBosses = 0xA3A9;
        public const ushort Sprites_RemoveAll = 0xA3B4;
        public const ushort SpriteBehavior_DragonSlayer_CheckForBosses = 0xA3E4;
        public const ushort SpriteBehavior_QMattock_CheckForBosses = 0xA408;
        public const ushort SpriteBehavior_QWingBoots_CheckForBosses = 0xA42C;
        public const ushort SpriteBehavior_BlackOnyx_CheckForBosses = 0xA450;
        public const ushort SpriteBehavior_Pendant_CheckForBosses = 0xA474;
        public const ushort SpriteBehavior_WingBootsDroppedByZorugeriru_LDA_QuestFlags = 0xA418;
        public const ushort ItemWingBootsRandom_JMP_Sprites_Remove = 0xA506;
        public const ushort Sprites_MaybeResetPhaseAndEnable = 0xA51B;
        public const ushort Sprite_Remove = 0xA523;
        public const ushort Screen_Is3Of4Visits = 0xA529;
        public const ushort Sprites_HasAnyEnemyOnScreen = 0xA53C;
        public const ushort SpriteBehaviorJumpTable = 0xA5E7;
        public const ushort Sprite_IsBehaviorPendingReady = 0xA885;
        public const ushort Sprites_HideSprite = 0xA8BF;
        public const ushort Sprite_SetVisible = 0xA8CE;
        public const ushort SpriteDropValueTable = 0xACED;
        public const ushort SpriteBehaviorScriptTable = 0xAD2D;
        public const ushort SpriteInteractionBoxTable = 0xB273;
        public const ushort SpriteHitBoxTable = 0xB4DF;
        public const ushort SpriteCategoryTable = 0xB544;
        public const ushort SpriteHPTable = 0xB5A9;
        public const ushort SpriteXPTable = 0xB60E;
        public const ushort SpriteDropIndexTable = 0xB672;
        public const ushort SpriteDamageTable = 0xB6D7;
        public const ushort SpriteMagicDefenseTable = 0xB73B;
        public const ushort MagicDamageTable = 0xB7A0;
        public const ushort WeaponStrengthTable = 0xB7A5;
        public const ushort MagicCostTable = 0xB7A9;
        // bank 14 free space used for hack injection
        public const ushort HackBank14Start = 0xBDC0;

        // bank 15 vanilla data addresses
        public const ushort SpriteImageBanks = 0xC259;

        // bank 15 vanilla code addresses (hook sites and callable routines)
        public const ushort SpriteChrBankSplit = 0xC282;
        public const ushort RoomLoad_JSR_SpriteUpload = 0xC2A6;
        public const ushort GameLoop_CheckUseCurrentItem_BNE_Return = 0xC47C;
        public const ushort GameLoop_CheckUseCurrentItem_LDA_SelectedItem = 0xC48B;
        public const ushort Player_ClearSelectedItem = 0xC4BF;
        public const ushort Player_FillHPAndMP_fillMPLoop = 0xC506;
        public const ushort TitleToWingbootsDurationTable = 0xC599;
        public const ushort Player_UseHourGlass_ReduceHP = 0xC5D8;
        public const ushort WingBootsDurationDecrement = 0xC5AE;
        public const ushort Player_UseMattock_LDA_MetatileID = 0xC637;
        public const ushort MattockAnimationTable = 0xC68F;
        public const ushort Player_PickUpBattleSuit_WeaponsCountBug = 0xC6F8;
        public const ushort Player_PickUpDragonSlayer_ArmoursCountBug = 0xC738;
        public const ushort Player_PickUp = 0xC764;
        public const ushort Player_PickUp_CheckMagicalRod = 0xC768;
        public const ushort Player_PickUp_checkGlove2 = 0xC7A5;
        public const ushort Player_PickUpGlove_DurationValue = 0xC7DD;
        public const ushort Player_PickUpPoison_DamageSoundIndex = 0xC845;
        public const ushort Player_PickUpItem = 0xC8CD;

        public const ushort Game_Init_JSR_Game_InitMMCAndBank = 0xC954;
        public const ushort Game_Init_JSR_Game_InitScreenAndMusic = Game_Init_JSR_Game_InitMMCAndBank + 3;
        public const ushort Game_InitScreenAndMusic = 0xCA78;
        public const ushort PPU_WaitUntilFlushed = 0xCAF7;
        public const ushort RoomLoad_SpriteBankSplit = 0xC282;
        public const ushort SpriteClear_STA_0700_Y = 0xCB84;
        public const ushort SpriteClear_Done = 0xCB8D;
        public const ushort Sprites_FlipRanges = 0xCBA8;
        public const ushort Game_InitMMCAndBank = 0xCBBF;
        public const ushort MMC1_UpdateROMBank = 0xCC1A;
        public const ushort MMC1_UpdateROMBank_SerialWrite = 0xCC21;
        public const ushort MMC1_EnsurePRG_FastPath = 0xCCD2;
        public const ushort SpriteUpload = 0xCDB5;
        public const ushort SpriteUpload_SpriteBankSplit = 0xCD93;
        public const ushort SpriteUpload_SpriteBankSubtract = 0xCD97;
        public const ushort SpritesChrTileCountTable = 0xCE1B;
        public const ushort HourGlassMusicIndex = 0xC5E7;
        public const ushort PPUDrain_Threshold = 0xCF5C;
        public const ushort PPUDrain_CopyLoop = 0xCF97;
        public const ushort PPUDrain_Continue = 0xCFA1;
        public const ushort PPUBuffer_WaitForCapacity = 0xCFCA;
        public const ushort PPUBuffer_QueueCommandOrLength = 0xCFDC;
        public const ushort PPUBuffer_QueueCommandOrLength_PLA = 0xCFE0;
        public const ushort Screen_LoadSpritePalette = 0xD062;
        public const ushort Sound_PlayEffect = 0xD0E4;
        public const ushort DeathMusicIndex = 0xD989;
        public const ushort Player_HandleDeath_InitGoldXP = 0xD99A;
        public const ushort Game_SetupAndLoadOutsideArea = 0xDADC;
        public const ushort Game_Start_JSR_Game_LoadFirstLevel = 0xDB2C;
        public const ushort Start_Mana = 0xDB30;
        public const ushort Screen_Load = 0xDD46;
        public const ushort SpawnInTemplePaletteIndex = 0xDD91;
        public const ushort SpawnInTempleMusicIndex = 0xDD9E;
        public const ushort GameEndKingsRoomMusicIndex = 0xDDE5;
        public const ushort GameEndKingsRoomPaletteIndex = 0xDDEE;
        public const ushort Game_EnterBuilding_STA_ActiveWeapon = 0xDE08;
        public const ushort Game_LoadFirstLevel = 0xDEA7;
        public const ushort Start_Health = 0xDEAF;
        public const ushort Start_Screen_Index = 0xDECB;
        public const ushort Game_LoadCurrentArea_LDX_Stage = 0xDF22;
        public const ushort Game_LoadCurrentArea_LoadPalette = 0xDF1D;
        public const ushort WorldToTilemapBankTable = 0xDF34;
        public const ushort WorldToTilemapPtrIndexTable = 0xDF3C;
        public const ushort WorldToPaletteTable = 0xDF4C;
        public const ushort WorldToMusicTable = 0xDF5C;
        public const ushort CheckShowPlayerMenu_BEQ_Return = 0xE01C;
        public const ushort GameLoop_CheckPauseGame_JSR_Sprites_FlipRanges = 0xE039;
        public const ushort Player_UpdatePosFromKnockback_LDA_08 = 0xE28C;
        public const ushort Palette_Check_Loop_CMP_X = 0xE54E;
        public const ushort Player_CheckHandleEnterDoor_enterScreen = 0xE565;
        public const ushort Palette_To_Music_Table_Palettes = 0xE569;
        public const ushort Palette_To_Music_Table_Music = 0xE570;
        public const ushort Player_EnterDoorToOutside_JMP_SetupArea = 0xE5d7;
        public const ushort BuildingToMusicTable = 0xE5FF;
        public const ushort BuildingToPaletteTable = 0xE609;
        public const ushort Player_CheckIfOnLadder = 0xE752;
        public const ushort Area_SetStateFromDoorDestination_STA_DoorReq = 0xE84c;
        public const ushort Player_CheckPushingBlock_Check3Springs = 0xE971;
        public const ushort SwTransTrunkScreen12To22PaletteIndex = 0xEA4A;
        public const ushort SwTransTrunkScreen22To12PaletteIndex = 0xEA4E;
        public const ushort HandleOtherWorldTransition_INY = 0xEA82;
        public const ushort OwTransTrunkScreen0Invalid = 0xEAB0;
        public const ushort OwTransTrunkRightApolune = 0xEAB5;
        public const ushort OwTransTrunkLeftApolune = 0xEABA;
        public const ushort OwTransTrunkRightForepaw = 0xEABF;
        public const ushort OwTransTrunkLeftForepaw = 0xEAC4;
        public const ushort OwTransApoluneLeft = 0xEACA;
        public const ushort OwTransApoluneRight = 0xEACF;
        public const ushort OwTransForepawLeft = 0xEAD4;
        public const ushort OwTransForepawRight = 0xEAD9;
        public const ushort OwTransMasconLeft = 0xEADE;
        public const ushort OwTransMasconRight = 0xEAE3;
        public const ushort OwTransVictimLeft = 0xEAE8;
        public const ushort OwTransVictimRight = 0xEAED;
        public const ushort OwTransConflateLeft = 0xEAF2;
        public const ushort OwTransDaybreakLeft = 0xEAF7;
        public const ushort OwTransDaybreakRight = 0xEAFC;
        public const ushort OwTransDartmoorTownRight = 0xEB01;
        public const ushort OwTransMistRightMascon = 0xEB07;
        public const ushort OwTransMistLeftMascon = 0xEB0C;
        public const ushort OwTransMistRightVictim = 0xEB11;
        public const ushort OwTransMistLeftVictim = 0xEB16;
        public const ushort OwTransBranchesRightConflate = 0xEB1C;
        public const ushort OwTransBranchesRightDaybreak = 0xEB21;
        public const ushort OwTransBranchesLeftDaybreak = 0xEB26;
        public const ushort OwTransDartmoorRightDartmoorTown = 0xEB2C;
        public const ushort Game_RunDoorRequirementHandler = 0xEB2F;
        public const ushort Game_UnlockDoorWithKey_afterUse = 0xEBD9;
        public const ushort Game_UnlockDoor = 0xEBE1;
        public const ushort Game_RunDoorRequirementHandler_BEQ_RTS = 0xEB32;
        public const ushort Game_RunDoorRequirementHandler_TAY = 0xEB35;
        public const ushort OpenDoorWithRingOfElf_ScriptID = 0xEBA9;
        public const ushort OpenDoorWithRingOfDworf_ScriptID = 0xEBB9;
        public const ushort OpenDoorWithDemonsRing_ScriptID = 0xEBC9;
        public const ushort Player_SetWeapon_CMP_WorldIndex = 0xEDF0;
        public const ushort BossMusicIndex = 0xefac;
        public const ushort EndGameTransitionMusicIndex = 0xefda;
        public const ushort SpriteDraw_Body = 0xF120;
        public const ushort SpriteDraw_NextTile = 0xF163;
        public const ushort SpriteDrawFlipped_Body = 0xF1D4;
        public const ushort SpriteDrawFlipped_NextTile = 0xF217;
        public const ushort SpriteDraw_AdvanceOAM = 0xF228;
        public const ushort TextBox_ClearTextTiles_LDY_20 = 0xF452;
        public const ushort TextBox_ClearTextTiles_Loop = 0xF455;
        public const ushort TextBox_ClearTextTiles_DEY = 0xF462;
        public const ushort TextBox_ShowNextChar_LDA_01 = 0xF472;
        public const ushort TextBox_ShowNextChar_IfReady_TimerMask = 0xf49f;
        public const ushort TextBox_DisplayMessage = 0xf4a2;
        public const ushort TextBox_DisplayMessage_BEQ_TextBox_ShowMessage = 0xf4a5;
        public const ushort TextBox_ShowMessage_RTS = 0xf557;
        public const ushort Item_DecodeCategory = 0xF785;
        public const ushort MMC1_LoadBankAndJump = 0xf859;
        public const ushort PPU_WriteTilesFromCHRRAM = 0xF89E;
        public const ushort MantraMusicIndex = 0xfc81;
        public const ushort ChooseContinue_TargetAddr = 0xFC8D;
        public const ushort Continue_InitXpGold = 0xFC8F;
        // bank 15 free space address range used for hack injection
        public const ushort HackBank15Start = 0xfcd0;
        public const ushort HackBank15End = 0xffe0; // one-past-end
    }

}
