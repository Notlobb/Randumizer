using System;
using System.Collections.Generic;

namespace FaxanaduRando.Randomizer
{
    internal class Dartmoor : Level
    {
        public const byte DartmoorEntrance = 0;
        public const byte FraternalScreen = 12;
        public const byte FraternalEntranceScreen = 16;
        public const byte DartmoorCityLeftScreen = 3;
        public const byte DartmoorExitScreen = 14;
        public const byte GrieveScreen = 20;
        public const byte SecondGrieveScreen = 22;

        public Dartmoor(WorldNumber number, byte[] content) : base(number, content)
        {
            Screens[DartmoorEntrance].Doors.Add(DoorId.DartmoorEntrance);
            if (GeneralOptions.ShuffleTowers && GeneralOptions.IncludeEvilOnesFortress)
            {
                Screens[2].Doors.Add(DoorId.EvilOnesLair);
            }
            else
            {
                Screens[2].Doors.Add(DoorId.DartmoorHouse1);
            }

            Screens[2].Doors.Add(DoorId.DartmoorHouse2);
            Screens[2].Doors.Add(DoorId.DartmoorHouse3);
            Screens[2].Doors.Add(DoorId.DartmoorHouse4);

            Screens[8].Doors.Add(DoorId.FarLeftDartmoor);
            Screens[FraternalScreen].Doors.Add(DoorId.CastleFraternal);
            Screens[FraternalEntranceScreen].Doors.Add(DoorId.CastleFraternalReturn);
            Screens[DartmoorExitScreen].Doors.Add(DoorId.DartmoorExit);
            Screens[GrieveScreen].Doors.Add(DoorId.KingGrieve);
            Screens[30].Doors.Add(DoorId.FraternalGuru);
            Screens[31].Doors.Add(DoorId.FraternalHouse);

            if (ShouldRandomizeScreens())
            {
                // boss-locked Wing Boots on the ledge by Castle Fraternal's door, to get back up from it. with
                // Update screens the screen's enemy stays: its ladder (UpdatedScreens) takes the hero back up
                if (!GeneralOptions.UpdateScreens)
                {
                    Screens[FraternalScreen].Sprites[1].ShouldBeShuffled = false;
                    Screens[FraternalScreen].Sprites[1].Id = Sprite.SpriteId.WingbootsBossLocked;
                    Screens[FraternalScreen].Sprites[1].SetY(11);
                }

                var spriteSet = SpriteSets.Sets[SecondGrieveScreen];
                spriteSet.Clear();

                var sprites = spriteSet.Sprites;

                sprites.Add(Sprite.FromCoords(Sprite.SpriteId.Wingboots, 14, 3));

                if (!GeneralOptions.UpdateScreens)
                {
                    // the second King Grieve's screen keeps only its item and the boss:
                    // no extra Wing Boots. its ladder up the left edge (UpdatedScreens) climbs to the top
                    var item = Sprite.FromCoords(Sprite.SpriteId.WingbootsBossLocked, 13, 4);
                    item.ShouldBeShuffled = false;
                    sprites.Add(item);
                }

                sprites.Add(Sprite.FromCoords(Sprite.SpriteId.KingGrieve, 7, 7));
            }
        }

        public override bool CreateSublevels(List<Screen> startScreens, List<Screen> endScreens, List<Screen> candidates, List<Screen> specialScreens, Random random, uint attempts)
        {
            bool result = CreateSublevel(startScreens[0], endScreens[0], candidates, specialScreens, random, SubLevel.Id.Dartmoor, attempts, highProbabilities: true);
            if (!result)
            {
                return result;
            }

            bool addedFirstFork = !specialScreens.Contains(Screens[4]);
            if (addedFirstFork)
            {
                result = CreateSublevel(Screens[1], endScreens[2], candidates, specialScreens, random, Screens[1].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            bool addedSecondFork = !specialScreens.Contains(Screens[GrieveScreen]);
            if (addedSecondFork)
            {
                result = CreateSublevel(Screens[26], endScreens[3], candidates, specialScreens, random, Screens[26].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            bool addedThirdFork = !specialScreens.Contains(Screens[24]);
            if (addedThirdFork)
            {
                result = CreateSublevel(Screens[24], endScreens[5], candidates, specialScreens, random, Screens[24].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            bool addedFourthFork = !specialScreens.Contains(Screens[6]);
            if (addedFourthFork)
            {
                result = CreateSublevel(Screens[6], endScreens[4], candidates, specialScreens, random, Screens[6].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            if (specialScreens.Contains(Screens[DartmoorExitScreen]))
            {
                return false;
            }

            result = CreateSublevel(startScreens[1], endScreens[1], candidates, specialScreens, random, SubLevel.Id.CastleFraternal, attempts, highProbabilities: true);
            if (!result)
            {
                return result;
            }

            if (specialScreens.Count > 0)
            {
                return false;
            }

            if (!addedFirstFork)
            {
                result = CreateSublevel(Screens[1], endScreens[2], candidates, specialScreens, random, Screens[1].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            if (!addedSecondFork)
            {
                result = CreateSublevel(Screens[26], endScreens[3], candidates, specialScreens, random, Screens[26].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            if (!addedThirdFork)
            {
                result = CreateSublevel(Screens[24], endScreens[5], candidates, specialScreens, random, Screens[24].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            if (!addedFourthFork)
            {
                result = CreateSublevel(Screens[6], endScreens[4], candidates, specialScreens, random, Screens[6].ParentSublevel, attempts, false, true);
                if (!result)
                {
                    return result;
                }
            }

            if (UnplacedCount(candidates) > 10)
            {
                return false;
            }

            Screens[SecondGrieveScreen].Sprites[0].Id = ItemRandomizer.GetRandomItem(random);

            return true;
        }

        public override List<Screen> GetCandidates(Random random)
        {
            var candidates = new List<Screen>();
            candidates.Add(Screens[5]);
            candidates.Add(Screens[7]);
            candidates.AddRange(Screens.GetRange(9, 2));
            candidates.Add(Screens[11]);
            if (GeneralOptions.UpdateScreens)
            {
                candidates.Add(Screens[13]);
                candidates.Add(Screens[15]);
                candidates.Add(Screens[28]);
            }
            candidates.Add(Screens[17]);
            candidates.Add(Screens[23]);
            //candidates.Add(Screens[26]);
            candidates.Add(Screens[27]);
            candidates.Add(Screens[29]);

            Util.ShuffleList(candidates, 0, candidates.Count - 1, random);
            return candidates;
        }

        public override void GetEnds(ref List<Screen> startScreens, ref List<Screen> endScreens, Random random)
        {
            startScreens = new List<Screen>();
            endScreens = new List<Screen>();

            startScreens.Add(Screens[DartmoorEntrance]);
            startScreens.Add(Screens[FraternalEntranceScreen]);

            endScreens.Add(Screens[2]);
            endScreens.Add(Screens[8]);
            endScreens.Add(Screens[18]);
            endScreens.Add(Screens[19]);
            endScreens.Add(Screens[SecondGrieveScreen]);
            endScreens.Add(Screens[31]);

            Util.ShuffleList(endScreens, 0, endScreens.Count - 1, random);
        }

        public override List<Screen> GetSpecialScreens(Random random)
        {
            var specialScreens = new List<Screen>();
            specialScreens.Add(Screens[4]);
            specialScreens.Add(Screens[6]);
            specialScreens.Add(Screens[FraternalScreen]);
            specialScreens.Add(Screens[DartmoorExitScreen]);
            specialScreens.Add(Screens[GrieveScreen]);
            specialScreens.Add(Screens[24]);
            specialScreens.Add(Screens[25]);

            Util.ShuffleList(specialScreens, 0, specialScreens.Count - 1, random);
            return specialScreens;
        }

        public override void SetupScreens()
        {
            // the screens the shuffle doesn't connect by their edges; every other screen without connections below gets
            // them from ScreenReach (Level.PrepareScreens)
            UnconnectedScreens.UnionWith(new byte[] { 3, 21 });

            startToSpecial[16] = FraternalScreen;

            Screens[GrieveScreen].FriendConnections[Direction.Down] = Screens[26];
            Screens[25].FriendEnds[Direction.Down] = Screens[30];

            Screens[4].FriendConnections[Direction.Up] = Screens[DartmoorCityLeftScreen];
            Screens[DartmoorCityLeftScreen].FriendConnections[Direction.Up] = Screens[1];

            Screens[1].Directions.Add(Direction.Left);
            Screens[1].Directions.Add(Direction.Right);
            Screens[1].OpenTilesLeft.Add(2);
            Screens[1].OpenTilesLeft.Add(3);
            Screens[1].OpenTilesLeft.Add(4);
            Screens[1].OpenTilesLeft.Add(5);
            Screens[1].SecondOpenTilesLeft.Add(9);
            Screens[1].SecondOpenTilesLeft.Add(10);
            Screens[1].SecondOpenTilesLeft.Add(11);
            Screens[1].OpenTilesRight.Add(2);
            Screens[1].OpenTilesRight.Add(3);
            Screens[1].OpenTilesRight.Add(4);
            Screens[1].OpenTilesRight.Add(5);
            //Screens[DartmoorCityLeftScreen].Directions.Add(Direction.Up);
            //Screens[DartmoorCityLeftScreen].Directions.Add(Direction.Down);
            //Screens[DartmoorCityLeftScreen].OpenTilesUp.Add(2);
            //Screens[DartmoorCityLeftScreen].OpenTilesDown.Add(5);
            Screens[4].Directions.Add(Direction.Left);
            //Screens[4].Directions.Add(Direction.Up);
            Screens[4].OpenTilesLeft.Add(2);
            Screens[4].OpenTilesLeft.Add(3);
            Screens[4].OpenTilesLeft.Add(4);
            Screens[4].OpenTilesLeft.Add(5);
            Screens[4].OpenTilesUp.Add(5);

            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[9].Directions.Add(Direction.Left);
                Screens[9].Directions.Add(Direction.Down);
                Screens[9].OpenTilesLeft.Add(1);
                Screens[9].OpenTilesLeft.Add(2);
                Screens[9].OpenTilesLeft.Add(3);
                Screens[9].OpenTilesDown.Add(13);
            }
            Screens[11].Directions.Add(Direction.Left);
            Screens[11].Directions.Add(Direction.Right);
            Screens[11].OpenTilesLeft.Add(9);
            Screens[11].OpenTilesLeft.Add(10);
            Screens[11].OpenTilesLeft.Add(11);
            Screens[11].OpenTilesRight.Add(4);
            Screens[11].OpenTilesRight.Add(5);
            Screens[11].OpenTilesRight.Add(6);
            Screens[11].OpenTilesRight.Add(9);
            Screens[11].OpenTilesRight.Add(10);
            Screens[11].OpenTilesRight.Add(11);
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[FraternalScreen].Directions.Add(Direction.Left);
                Screens[FraternalScreen].Directions.Add(Direction.Up);
                Screens[FraternalScreen].OpenTilesLeft.Add(6);
                Screens[FraternalScreen].OpenTilesLeft.Add(7);
                Screens[FraternalScreen].OpenTilesLeft.Add(8);
                Screens[FraternalScreen].OpenTilesLeft.Add(9);
                Screens[FraternalScreen].OpenTilesUp.Add(13);
            }
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[13].Directions.Add(Direction.Left);
                Screens[13].Directions.Add(Direction.Right);
                Screens[13].Directions.Add(Direction.Up);
                Screens[13].OpenTilesLeft.Add(2);
                Screens[13].OpenTilesLeft.Add(3);
                Screens[13].OpenTilesRight.Add(5);
                Screens[13].OpenTilesRight.Add(6);
                Screens[13].OpenTilesRight.Add(7);
                Screens[13].OpenTilesRight.Add(8);
                Screens[13].OpenTilesUp.Add(2);
            }

            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[15].Directions.Add(Direction.Up);
                Screens[15].Directions.Add(Direction.Down);
                Screens[15].Directions.Add(Direction.Right);
                Screens[15].OpenTilesUp.Add(14);
                Screens[15].OpenTilesDown.Add(1);
                Screens[15].OpenTilesDown.Add(2);
                Screens[15].OpenTilesRight.Add(4);
                Screens[15].OpenTilesRight.Add(5);
                Screens[15].OpenTilesRight.Add(6);
            }
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[19].Directions.Add(Direction.Right);
                //Screens[19].Directions.Add(Direction.Down);
                Screens[19].OpenTilesRight.Add(1);
                Screens[19].OpenTilesRight.Add(2);
                Screens[19].OpenTilesRight.Add(3);
                //Screens[19].OpenTilesDown.Add(9);
            }
            Screens[GrieveScreen].Directions.Add(Direction.Left);
            //Screens[GrieveScreen].Directions.Add(Direction.Down);
            Screens[GrieveScreen].OpenTilesLeft.Add(1);
            Screens[GrieveScreen].OpenTilesLeft.Add(2);
            Screens[GrieveScreen].OpenTilesLeft.Add(3);
            Screens[GrieveScreen].OpenTilesDown.Add(6);
            Screens[SecondGrieveScreen].Directions.Add(Direction.Left);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(1);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(2);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(3);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(4);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(5);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(6);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(7);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(8);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(9);
            Screens[SecondGrieveScreen].OpenTilesLeft.Add(10);

            Screens[25].Directions.Add(Direction.Left);
            Screens[25].Directions.Add(Direction.Right);
            Screens[25].OpenTilesLeft.Add(8);
            Screens[25].OpenTilesLeft.Add(9);
            Screens[25].OpenTilesLeft.Add(10);
            Screens[25].OpenTilesLeft.Add(11);
            Screens[25].OpenTilesRight.Add(7);
            Screens[25].OpenTilesRight.Add(8);
            Screens[25].OpenTilesRight.Add(9);
            Screens[25].OpenTilesRight.Add(10);
            Screens[25].OpenTilesDown.Add(14);
            if (GeneralOptions.UpdateScreens)
            {
                Screens[25].OpenTilesLeft.Add(2);
                Screens[25].OpenTilesLeft.Add(3);
                Screens[25].OpenTilesLeft.Add(4);
                Screens[25].OpenTilesLeft.Add(5);
                Screens[25].OpenTilesRight.Add(2);
                Screens[25].OpenTilesRight.Add(3);
                Screens[25].OpenTilesRight.Add(4);
                Screens[25].OpenTilesRight.Add(5);
            }

            Screens[26].Directions.Add(Direction.Left);
            Screens[26].Directions.Add(Direction.Right);
            //Screens[26].Directions.Add(Direction.Up);
            Screens[26].OpenTilesLeft.Add(2);
            Screens[26].OpenTilesLeft.Add(3);
            Screens[26].OpenTilesLeft.Add(4);
            Screens[26].OpenTilesLeft.Add(5);
            Screens[26].SecondOpenTilesLeft.Add(7);
            Screens[26].SecondOpenTilesLeft.Add(8);
            Screens[26].SecondOpenTilesLeft.Add(9);
            Screens[26].SecondOpenTilesLeft.Add(10);
            Screens[26].OpenTilesRight.Add(2);
            Screens[26].OpenTilesRight.Add(3);
            Screens[26].OpenTilesRight.Add(4);
            Screens[26].OpenTilesRight.Add(5);
            Screens[26].OpenTilesUp.Add(6);
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[27].Directions.Add(Direction.Left);
                Screens[27].Directions.Add(Direction.Right);
                Screens[27].Directions.Add(Direction.Down);
                Screens[27].OpenTilesLeft.Add(2);
                Screens[27].OpenTilesLeft.Add(3);
                Screens[27].OpenTilesLeft.Add(4);
                Screens[27].OpenTilesLeft.Add(5);
                Screens[27].OpenTilesRight.Add(2);
                Screens[27].OpenTilesRight.Add(3);
                Screens[27].OpenTilesRight.Add(4);
                Screens[27].OpenTilesRight.Add(5);
                Screens[27].OpenTilesDown.Add(2);
            }
            Screens[28].Directions.Add(Direction.Left);
            Screens[28].Directions.Add(Direction.Right);
            Screens[28].OpenTilesLeft.Add(2);
            Screens[28].OpenTilesLeft.Add(3);
            Screens[28].OpenTilesLeft.Add(4);
            Screens[28].OpenTilesLeft.Add(5);
            Screens[28].OpenTilesRight.Add(3);
            Screens[28].OpenTilesRight.Add(4);
            Screens[28].OpenTilesRight.Add(5);
            Screens[28].OpenTilesRight.Add(5);
            Screens[28].OpenTilesRight.Add(6);
            Screens[28].OpenTilesRight.Add(7);
            Screens[28].OpenTilesRight.Add(8);
            Screens[28].OpenTilesRight.Add(9);
            Screens[28].OpenTilesRight.Add(10);
            Screens[28].OpenTilesRight.Add(11);
        }
    }
}
