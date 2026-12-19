using System;
using System.Collections.Generic;

namespace FaxanaduRando.Randomizer
{
    public class Mist : Level
    {
        public const byte TowerOfSufferScreen = 0;
        public const byte MasconTowerScreen = 1;
        public const byte MistGuruScreen = 6;
        public const byte MasconLeftScreen = 9;
        public const byte MasconRightScreen = 12;
        public const byte MistSecretShopScreen = 13;
        public const byte MistEntranceScreen = 17;
        public const byte TowerOfMistScreen = 23;
        public const byte MistExitScreen = 31; 
        public const byte VictimTowerScreen = 32;
        public const byte VictimLeftScreen = 34;
        public const byte VictimRightScreen = 37;
        public const byte FireMageScreen = 41;
        public const byte PendantScreen = 52;
        public const byte TowerOfSufferEntranceScreen = 62;
        public const byte TowerOfMistElixirScreen = 65;
        public const byte TowerOfMistEntranceScreen = 69;
        public const byte BlackOnyxScreen = 76;
        public const byte MasconTowerEndScreen = 77;
        public const byte MasconTowerEntranceScreen = 79;
        public const byte VictimTowerEntranceScreen = 80;

        private SubLevel.Id firstTowerId;
        private SubLevel.Id secondTowerId;
        private SubLevel.Id thirdTowerId;

        public static Screen End1 = null;
        public static Screen Middle1 = null;
        public static Screen Middle2 = null;
        public static Screen End2 = null;

        public Mist(WorldNumber number, byte[] content) : base(number, content)
        {
            Screens[MistEntranceScreen].Doors.Add(DoorId.MistEntrance);
            Screens[TowerOfSufferScreen].Doors.Add(DoorId.TowerOfSuffer);
            Screens[TowerOfSufferEntranceScreen].Doors.Add(DoorId.TowerOfSufferReturn);
            Screens[MasconTowerScreen].Doors.Add(DoorId.MasconTower);
            Screens[MasconTowerEntranceScreen].Doors.Add(DoorId.MasconTowerReturn);
            Screens[MistGuruScreen].Doors.Add(DoorId.MistSmallHouse);
            Screens[MistGuruScreen].Doors.Add(DoorId.MistGuru);
            Screens[MistGuruScreen].Doors.Add(DoorId.BirdHospital);
            Screens[MistSecretShopScreen].Doors.Add(DoorId.MistSecretShop);
            Screens[22].Doors.Add(DoorId.MistLargeHouse);
            Screens[TowerOfMistScreen].Doors.Add(DoorId.TowerOfMist);
            Screens[TowerOfMistEntranceScreen].Doors.Add(DoorId.TowerOfMistReturn);
            Screens[MistExitScreen].Doors.Add(DoorId.AceKeyHouse);
            Screens[MistExitScreen].Doors.Add(DoorId.MistExit);
            Screens[VictimTowerScreen].Doors.Add(DoorId.VictimTower);
            Screens[VictimTowerEntranceScreen].Doors.Add(DoorId.VictimTowerReturn);
            Screens[FireMageScreen].Doors.Add(DoorId.FireMage);
        }

        public override void GetEnds(ref List<Screen> startScreens, ref List<Screen> endScreens, Random random)
        {
            startScreens = new List<Screen>();
            startScreens.Add(Screens[17]);
            endScreens = new List<Screen>();
            if (random.Next(0, 2) == 0)
            {
                startScreens.Add(Screens[MasconRightScreen]);
                startScreens.Add(Screens[VictimRightScreen]);
                endScreens.Add(Screens[MasconLeftScreen]);
                endScreens.Add(Screens[VictimLeftScreen]);
            }
            else
            {
                startScreens.Add(Screens[VictimRightScreen]);
                startScreens.Add(Screens[MasconRightScreen]);
                endScreens.Add(Screens[VictimLeftScreen]);
                endScreens.Add(Screens[MasconLeftScreen]);
            }

            if (random.Next(0, 2) == 0)
            {
                (startScreens[1], endScreens[0]) = (endScreens[0], startScreens[1]);
            }

            if (random.Next(0, 2) == 0)
            {
                (startScreens[2], endScreens[1]) = (endScreens[1], startScreens[2]);
            }

            var possibleEnds = new List<Screen>() { Screens[BlackOnyxScreen] };
            possibleEnds.Add(Screens[PendantScreen]);
            possibleEnds.Add(Screens[TowerOfMistElixirScreen]);
            possibleEnds.Add(Screens[MasconTowerEndScreen]);
            possibleEnds.Add(Screens[FireMageScreen]);
            possibleEnds.Add(Screens[MistGuruScreen]);
            possibleEnds.Add(Screens[50]);

            int shuffleIndex = ItemOptions.ShuffleItems == ItemOptions.ItemShuffle.Unchanged ? 2 : 0;
            Util.ShuffleList(possibleEnds, shuffleIndex, possibleEnds.Count - 1, random);

            startScreens.Add(Screens[VictimTowerEntranceScreen]);
            startScreens.Add(Screens[MasconTowerEntranceScreen]);
            startScreens.Add(Screens[TowerOfSufferEntranceScreen]);
            startScreens.Add(Screens[TowerOfMistEntranceScreen]);
            firstTowerId = SubLevel.Id.VictimTower;
            secondTowerId = SubLevel.Id.TowerOfSuffer;
            thirdTowerId = SubLevel.Id.TowerOfMist;

            possibleEnds.Insert(shuffleIndex, Screens[TowerOfMistScreen]);
            Util.ShuffleList(possibleEnds, shuffleIndex, possibleEnds.Count - 3, random);
            endScreens.AddRange(possibleEnds);
        }

        public override List<Screen> GetCandidates(Random random)
        {
            var candidates = new List<Screen>();
            if (GeneralOptions.UpdateScreens)
            {
                candidates.Add(Screens[4]);
            }
            candidates.Add(Screens[7]);
            candidates.Add(Screens[8]);
            candidates.Add(Screens[14]);
            candidates.Add(Screens[15]);
            candidates.Add(Screens[16]);
            candidates.Add(Screens[18]);
            candidates.Add(Screens[19]);
            candidates.Add(Screens[21]);
            candidates.AddRange(Screens.GetRange(24, 5));
            candidates.Add(Screens[29]);
            candidates.Add(Screens[30]);
            candidates.Add(Screens[38]);
            candidates.Add(Screens[42]);
            candidates.Add(Screens[44]);
            candidates.Add(Screens[45]);
            candidates.Add(Screens[46]);
            candidates.Add(Screens[47]);
            candidates.Add(Screens[48]);
            candidates.Add(Screens[49]);
            candidates.Add(Screens[51]);
            candidates.Add(Screens[53]);
            candidates.Add(Screens[54]);
            candidates.Add(Screens[55]);
            candidates.Add(Screens[56]);
            candidates.Add(Screens[57]);
            candidates.Add(Screens[59]);
            candidates.Add(Screens[60]);
            candidates.Add(Screens[61]);
            candidates.Add(Screens[63]);
            candidates.Add(Screens[64]);
            candidates.AddRange(Screens.GetRange(66, 2));
            candidates.Add(Screens[70]);
            candidates.Add(Screens[71]);
            candidates.Add(Screens[73]);
            candidates.Add(Screens[74]);
            candidates.Add(Screens[75]);

            Util.ShuffleList(candidates, 0, candidates.Count - 1, random);
            return candidates;
        }

        public override List<Screen> GetSpecialScreens(Random random)
        {
            var specialScreens = new List<Screen>();
            specialScreens.Add(Screens[5]);
            specialScreens.Add(Screens[20]);
            specialScreens.Add(Screens[22]);
            specialScreens.Add(Screens[MistExitScreen]);
            specialScreens.Add(Screens[39]);
            specialScreens.Add(Screens[33]);
            specialScreens.Add(Screens[72]);

            Util.ShuffleList(specialScreens, 0, specialScreens.Count - 1, random);
            return specialScreens;
        }

        public override bool CreateSublevels(List<Screen> startScreens, List<Screen> endScreens, List<Screen> candidates, List<Screen> specialScreens, Random random, uint attempts)
        {
            Screens[5].OpenTilesLeft = new HashSet<byte>();
            Screens[5].OpenTilesRight = new HashSet<byte>();
            if (random.Next(0, 2) == 0)
            {
                Screens[5].OpenTilesLeft.Add(2);
                Screens[5].OpenTilesLeft.Add(3);
                Screens[5].OpenTilesLeft.Add(4);
                Screens[5].OpenTilesLeft.Add(5);
                Screens[5].SecondOpenTilesLeft.Add(7);
                Screens[5].SecondOpenTilesLeft.Add(8);
                Screens[5].SecondOpenTilesLeft.Add(9);
                Screens[5].SecondOpenTilesLeft.Add(10);
                Screens[5].OpenTilesRight.Add(1);
                Screens[5].OpenTilesRight.Add(2);
                Screens[5].OpenTilesRight.Add(3);
                Screens[5].OpenTilesRight.Add(4);
                Screens[5].OpenTilesRight.Add(7);
                Screens[5].OpenTilesRight.Add(7);
                Screens[5].OpenTilesRight.Add(8);
                Screens[5].OpenTilesRight.Add(9);
                Screens[5].OpenTilesRight.Add(10);
            }
            else
            {
                Screens[5].OpenTilesLeft.Add(2);
                Screens[5].OpenTilesLeft.Add(3);
                Screens[5].OpenTilesLeft.Add(4);
                Screens[5].OpenTilesLeft.Add(5);
                Screens[5].OpenTilesLeft.Add(7);
                Screens[5].OpenTilesLeft.Add(8);
                Screens[5].OpenTilesLeft.Add(9);
                Screens[5].OpenTilesLeft.Add(10);
                Screens[5].OpenTilesRight.Add(1);
                Screens[5].OpenTilesRight.Add(2);
                Screens[5].OpenTilesRight.Add(3);
                Screens[5].OpenTilesRight.Add(4);
                Screens[5].SecondOpenTilesRight.Add(7);
                Screens[5].SecondOpenTilesRight.Add(8);
                Screens[5].SecondOpenTilesRight.Add(9);
                Screens[5].SecondOpenTilesRight.Add(10);
            }

            Screens[57].OpenTilesLeft = new HashSet<byte>();
            Screens[57].OpenTilesRight = new HashSet<byte>();
            if (random.Next(0, 2) == 0)
            {
                Screens[57].OpenTilesLeft.Add(8);
                Screens[57].OpenTilesLeft.Add(9);
                Screens[57].OpenTilesLeft.Add(10);
                Screens[57].OpenTilesLeft.Add(11);
                Screens[57].OpenTilesRight.Add(8);
                Screens[57].OpenTilesRight.Add(9);
                Screens[57].OpenTilesRight.Add(10);
                Screens[57].OpenTilesRight.Add(11);
            }
            else
            {
                Screens[57].OpenTilesLeft.Add(1);
                Screens[57].OpenTilesLeft.Add(2);
                Screens[57].OpenTilesLeft.Add(3);
                Screens[57].OpenTilesLeft.Add(4);
                Screens[57].OpenTilesRight.Add(1);
                Screens[57].OpenTilesRight.Add(2);
                Screens[57].OpenTilesRight.Add(3);
                Screens[57].OpenTilesRight.Add(4);
            }

            Screens[66].OpenTilesLeft = new HashSet<byte>();
            Screens[66].OpenTilesRight = new HashSet<byte>();

            if (random.Next(0, 2) == 0)
            {
                Screens[66].OpenTilesLeft.Add(8);
                Screens[66].OpenTilesLeft.Add(9);
                Screens[66].OpenTilesLeft.Add(10);
                Screens[66].OpenTilesLeft.Add(11);
                Screens[66].OpenTilesRight.Add(8);
                Screens[66].OpenTilesRight.Add(9);
                Screens[66].OpenTilesRight.Add(10);
                Screens[66].OpenTilesRight.Add(11);
            }
            else
            {
                Screens[66].OpenTilesLeft.Add(1);
                Screens[66].OpenTilesLeft.Add(2);
                Screens[66].OpenTilesLeft.Add(3);
                Screens[66].OpenTilesRight.Add(3);
                Screens[66].OpenTilesRight.Add(4);
                Screens[66].OpenTilesRight.Add(5);
                Screens[66].OpenTilesRight.Add(6);
            }

            Screens[67].OpenTilesLeft = new HashSet<byte>();
            Screens[67].OpenTilesRight = new HashSet<byte>();
            if (random.Next(0, 2) == 0)
            {
                Screens[67].OpenTilesLeft.Add(8);
                Screens[67].OpenTilesLeft.Add(9);
                Screens[67].OpenTilesLeft.Add(10);
                Screens[67].OpenTilesLeft.Add(11);
                Screens[67].OpenTilesRight.Add(8);
                Screens[67].OpenTilesRight.Add(9);
                Screens[67].OpenTilesRight.Add(10);
                Screens[67].OpenTilesRight.Add(11);
            }
            else
            {
                Screens[67].OpenTilesLeft.Add(3);
                Screens[67].OpenTilesLeft.Add(4);
                Screens[67].OpenTilesLeft.Add(5);
                Screens[67].OpenTilesLeft.Add(6);
                Screens[67].OpenTilesRight.Add(1);
                Screens[67].OpenTilesRight.Add(2);
                Screens[67].OpenTilesRight.Add(3);
            }

            if (random.Next(0, 2) == 0)
            {
                Screens[MasconTowerEntranceScreen].FriendConnections[Direction.Left] = Screens[78];
            }
            else
            {
                Screens[MasconTowerEntranceScreen].FriendConnections = new Dictionary<Direction, Screen>();
            }

            if (random.Next(0, 2) == 0)
            {
                Screens[3].FriendConnections[Direction.Left] = Screens[2];
            }
            else
            {
                Screens[3].FriendConnections = new Dictionary<Direction, Screen>();
            }

            bool result = CreateSublevel(startScreens[0], endScreens[0], candidates, specialScreens, random, SubLevel.Id.EarlyMist, attempts);
            if (!result)
            {
                return result;
            }

            if (GeneralOptions.ShuffleSegments != GeneralOptions.SegmentShuffle.AllSegments)
            {
                result = CreateSublevel(startScreens[1], endScreens[1], candidates, specialScreens, random, SubLevel.Id.MiddleMist, attempts);
                if (!result)
                {
                    return result;
                }
            }

            result = CreateSublevel(startScreens[2], endScreens[2], candidates, specialScreens, random, SubLevel.Id.LateMist, attempts);
            if (!result)
            {
                return result;
            }

            if (GeneralOptions.ShuffleSegments == GeneralOptions.SegmentShuffle.AllSegments)
            {
                if (specialScreens.Contains(Screens[MistExitScreen]))
                {
                    return false;
                }

                result = CreateSublevel(startScreens[1], endScreens[1], candidates, specialScreens, random, SubLevel.Id.MiddleMist, attempts);
                if (!result)
                {
                    return result;
                }
            }

            result = CreateSublevel(Screens[3], Screens[MasconTowerScreen], candidates, specialScreens, random, Screens[MasconLeftScreen].ParentSublevel, attempts, false);
            if (!result)
            {
                return result;
            }

            if (specialScreens.Contains(Screens[MistExitScreen]))
            {
                return false;
            }

            result = CreateSublevel(startScreens[3], endScreens[3], candidates, specialScreens, random, firstTowerId, attempts);
            if (!result)
            {
                return result;
            }

            result = CreateSublevel(startScreens[4], endScreens[4], candidates, specialScreens, random, SubLevel.Id.MasconTower, attempts);
            if (!result)
            {
                return result;
            }

            result = CreateSublevel(startScreens[5], endScreens[5], candidates, specialScreens, random, secondTowerId, attempts);
            if (!result)
            {
                return result;
            }

            result = CreateSublevel(startScreens[6], endScreens[6], candidates, specialScreens, random, thirdTowerId, attempts);
            if (!result)
            {
                return result;
            }

            if (specialScreens.Count > 0)
            {
                return false;
            }

            result = CreateSublevel(Screens[40], endScreens[7], candidates, specialScreens, random, Screens[40].ParentSublevel, attempts, false);
            if (!result)
            {
                return result;
            }

            Screens[72].Directions.Add(Direction.Right);
            Screens[72].AvailableDirections.Add(Direction.Right);
            result = CreateSublevel(Screens[72], endScreens[8], candidates, specialScreens, random, Screens[72].ParentSublevel, attempts, false);
            Screens[72].Directions.Remove(Direction.Right);
            Screens[72].AvailableDirections.Remove(Direction.Right);
            if (!result)
            {
                return result;
            }

            result = CreateSublevel(Screens[5], endScreens[9], candidates, specialScreens, random, Screens[5].ParentSublevel, attempts, false);
            if (!result)
            {
                return result;
            }

            if (UnplacedCount(candidates) > 15)
            {
                return false;
            }

            Screens[MasconTowerScreen].ScrollData.Down = MasconLeftScreen;
            Screens[2].ScrollData.Down = MasconLeftScreen;
            Screens[29].ScrollData.Down = VictimTowerEntranceScreen;
            Screens[44].ScrollData.Down = 44;
            Screens[50].ScrollData.Down = 50;
            Screens[64].ScrollData.Down = 64;

            End1 = endScreens[0];
            Middle1 = startScreens[1];
            Middle2 = endScreens[1];
            End2 = startScreens[2];

            return result;
        }

        public override void SetupScreens()
        {
            // the screens the shuffle doesn't connect by their edges; every other screen without connections below gets
            // them from ScreenReach (Level.PrepareScreens)
            UnconnectedScreens.UnionWith(new byte[] { 0, 10, 11, 13, 32, 35, 36, 58, 68, 81, 82 });

            startToSpecial[TowerOfSufferEntranceScreen] = 5;
            startToSpecial[VictimTowerEntranceScreen] = 39;

            Screens[MasconLeftScreen].FriendEnds[Direction.Up] = Screens[3];
            Screens[5].FriendEnds[Direction.Up] = Screens[TowerOfSufferScreen];

            Screens[20].FriendEnds[Direction.Up] = Screens[MistSecretShopScreen];
            Screens[39].FriendEnds[Direction.Up] = Screens[VictimTowerScreen];
            Screens[33].FriendConnections[Direction.Down] = Screens[40];

            Screens[MasconTowerScreen].Directions.Add(Direction.Right);
            Screens[MasconTowerScreen].OpenTilesRight.Add(2);
            Screens[MasconTowerScreen].OpenTilesRight.Add(3);
            Screens[MasconTowerScreen].OpenTilesRight.Add(4);
            Screens[MasconTowerScreen].OpenTilesRight.Add(5);
            Screens[MasconTowerScreen].OpenTilesRight.Add(6);
            Screens[MasconTowerScreen].OpenTilesRight.Add(7);
            Screens[MasconTowerScreen].OpenTilesRight.Add(8);
            Screens[MasconTowerScreen].OpenTilesRight.Add(9);
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[4].Directions.Add(Direction.Up);
                Screens[4].Directions.Add(Direction.Right);
                Screens[4].OpenTilesRight.Add(2);
                Screens[4].OpenTilesRight.Add(3);
                Screens[4].OpenTilesRight.Add(4);
                Screens[4].OpenTilesRight.Add(5);
                Screens[4].OpenTilesRight.Add(7);
                Screens[4].OpenTilesRight.Add(8);
                Screens[4].OpenTilesRight.Add(9);
                Screens[4].OpenTilesRight.Add(10);
                Screens[4].OpenTilesUp.Add(2);
            }
            Screens[5].Directions.Add(Direction.Left);
            Screens[5].Directions.Add(Direction.Right);
            Screens[5].Directions.Add(Direction.Down);
            Screens[5].OpenTilesDown.Add(2);
            Screens[6].Directions.Add(Direction.Left);
            Screens[6].OpenTilesLeft.Add(1);
            Screens[6].OpenTilesLeft.Add(2);
            Screens[6].OpenTilesLeft.Add(3);
            Screens[6].OpenTilesLeft.Add(4);
            Screens[6].OpenTilesLeft.Add(5);
            Screens[6].OpenTilesLeft.Add(6);
            Screens[6].OpenTilesLeft.Add(7);
            Screens[6].OpenTilesLeft.Add(8);
            Screens[6].OpenTilesLeft.Add(9);
            Screens[6].OpenTilesLeft.Add(10);
            Screens[9].Directions.Add(Direction.Left);
            //Screens[9].Directions.Add(Direction.Up);
            Screens[9].OpenTilesLeft.Add(0);
            Screens[9].OpenTilesLeft.Add(1);
            Screens[9].OpenTilesLeft.Add(2);
            Screens[9].OpenTilesLeft.Add(3);
            Screens[9].OpenTilesLeft.Add(4);
            Screens[9].OpenTilesLeft.Add(5);
            Screens[9].OpenTilesLeft.Add(6);
            Screens[9].OpenTilesLeft.Add(7);
            Screens[9].OpenTilesLeft.Add(8);
            Screens[9].OpenTilesLeft.Add(9);
            Screens[9].OpenTilesLeft.Add(10);
            Screens[9].OpenTilesUp.Add(12);
            Screens[12].Directions.Add(Direction.Down);
            Screens[12].OpenTilesDown.Add(3);

            Screens[19].Directions.Add(Direction.Left);
            Screens[19].Directions.Add(Direction.Right);
            Screens[19].OpenTilesLeft.Add(7);
            Screens[19].OpenTilesLeft.Add(8);
            Screens[19].OpenTilesLeft.Add(9);
            Screens[19].OpenTilesLeft.Add(10);
            Screens[19].OpenTilesRight.Add(7);
            Screens[19].OpenTilesRight.Add(8);
            Screens[19].OpenTilesRight.Add(9);
            Screens[19].OpenTilesRight.Add(10);
            Screens[20].Directions.Add(Direction.Left);
            Screens[20].Directions.Add(Direction.Right);
            Screens[20].OpenTilesLeft.Add(2);
            Screens[20].OpenTilesLeft.Add(3);
            Screens[20].OpenTilesLeft.Add(4);
            Screens[20].SecondOpenTilesLeft.Add(7);
            Screens[20].SecondOpenTilesLeft.Add(8);
            Screens[20].SecondOpenTilesLeft.Add(9);
            Screens[20].SecondOpenTilesLeft.Add(10);
            Screens[20].OpenTilesRight.Add(7);
            Screens[20].OpenTilesRight.Add(8);
            Screens[20].OpenTilesRight.Add(9);
            Screens[20].OpenTilesRight.Add(10);
            Screens[28].Directions.Add(Direction.Left);
            Screens[28].Directions.Add(Direction.Right);
            Screens[28].OpenTilesLeft.Add(7);
            Screens[28].OpenTilesLeft.Add(8);
            Screens[28].OpenTilesLeft.Add(9);
            Screens[28].OpenTilesLeft.Add(10);
            Screens[28].OpenTilesLeft.Add(11);
            Screens[28].OpenTilesRight.Add(7);
            Screens[28].OpenTilesRight.Add(8);
            Screens[28].OpenTilesRight.Add(9);
            Screens[28].OpenTilesRight.Add(10);
            Screens[33].Directions.Add(Direction.Left);
            //Screens[33].Directions.Add(Direction.Down);
            Screens[33].OpenTilesLeft.Add(5);
            Screens[33].OpenTilesLeft.Add(6);
            Screens[33].OpenTilesLeft.Add(7);
            Screens[33].OpenTilesLeft.Add(8);
            Screens[33].OpenTilesDown.Add(13);
            Screens[34].Directions.Add(Direction.Down);
            Screens[34].OpenTilesDown.Add(3);
            Screens[37].Directions.Add(Direction.Down);
            Screens[37].OpenTilesDown.Add(4);
            Screens[39].Directions.Add(Direction.Left);
            Screens[39].Directions.Add(Direction.Right);
            Screens[39].OpenTilesLeft.Add(7);
            Screens[39].OpenTilesLeft.Add(8);
            Screens[39].OpenTilesLeft.Add(9);
            Screens[39].OpenTilesLeft.Add(10);
            Screens[39].OpenTilesRight.Add(1);
            Screens[39].OpenTilesRight.Add(2);
            Screens[39].OpenTilesRight.Add(3);
            Screens[39].OpenTilesRight.Add(4);
            Screens[39].OpenTilesRight.Add(7);
            Screens[39].OpenTilesRight.Add(8);
            Screens[39].OpenTilesRight.Add(9);
            Screens[39].OpenTilesRight.Add(10);
            Screens[40].Directions.Add(Direction.Left);
            Screens[40].Directions.Add(Direction.Right);
            Screens[40].SecondOpenTilesLeft.Add(1);
            Screens[40].SecondOpenTilesLeft.Add(2);
            Screens[40].SecondOpenTilesLeft.Add(3);
            Screens[40].SecondOpenTilesLeft.Add(4);
            Screens[40].OpenTilesLeft.Add(7);
            Screens[40].OpenTilesLeft.Add(8);
            Screens[40].OpenTilesLeft.Add(9);
            Screens[40].OpenTilesLeft.Add(10);
            Screens[40].OpenTilesRight.Add(7);
            Screens[40].OpenTilesRight.Add(8);
            Screens[40].OpenTilesRight.Add(9);
            Screens[40].OpenTilesRight.Add(10);
            Screens[54].Directions.Add(Direction.Right);
            Screens[54].Directions.Add(Direction.Up);
            Screens[54].OpenTilesRight.Add(1);
            Screens[54].OpenTilesRight.Add(2);
            Screens[54].OpenTilesRight.Add(3);
            Screens[54].OpenTilesRight.Add(4);
            Screens[54].OpenTilesRight.Add(5);
            Screens[54].OpenTilesRight.Add(6);
            Screens[54].OpenTilesRight.Add(7);
            Screens[54].OpenTilesRight.Add(8);
            Screens[54].OpenTilesRight.Add(9);
            Screens[54].OpenTilesRight.Add(10);
            Screens[54].OpenTilesRight.Add(11);
            Screens[54].OpenTilesUp.Add(1);
            Screens[55].Directions.Add(Direction.Right);
            Screens[55].Directions.Add(Direction.Down);
            Screens[55].OpenTilesRight.Add(8);
            Screens[55].OpenTilesRight.Add(9);
            Screens[55].OpenTilesRight.Add(10);
            Screens[55].OpenTilesRight.Add(11);
            Screens[55].OpenTilesDown.Add(5);
            if (GeneralOptions.UpdateScreens)
            {
                Screens[55].OpenTilesDown.Add(2);
                Screens[55].OpenTilesRight.Add(1);
                Screens[55].OpenTilesRight.Add(2);
                Screens[55].OpenTilesRight.Add(3);
                Screens[55].OpenTilesRight.Add(4);
                Screens[55].Directions.Add(Direction.Left);
                Screens[55].OpenTilesLeft.Add(5);
                Screens[55].OpenTilesLeft.Add(6);
                Screens[55].OpenTilesLeft.Add(7);
                Screens[55].OpenTilesLeft.Add(8);
                Screens[55].OpenTilesLeft.Add(9);
                Screens[55].OpenTilesLeft.Add(10);
                Screens[55].OpenTilesLeft.Add(11);
            }

            Screens[56].Directions.Add(Direction.Left);
            Screens[56].Directions.Add(Direction.Right);
            Screens[56].OpenTilesLeft.Add(8);
            Screens[56].OpenTilesLeft.Add(9);
            Screens[56].OpenTilesLeft.Add(10);
            Screens[56].OpenTilesLeft.Add(11);
            Screens[56].OpenTilesRight.Add(8);
            Screens[56].OpenTilesRight.Add(9);
            Screens[56].OpenTilesRight.Add(10);
            Screens[56].OpenTilesRight.Add(11);
            Screens[57].Directions.Add(Direction.Left);
            Screens[57].Directions.Add(Direction.Right);
            Screens[59].Directions.Add(Direction.Right);
            Screens[59].Directions.Add(Direction.Up);
            Screens[59].OpenTilesRight.Add(2);
            Screens[59].OpenTilesRight.Add(3);
            Screens[59].OpenTilesRight.Add(4);
            Screens[59].OpenTilesRight.Add(5);
            Screens[59].OpenTilesUp.Add(2);
            //Screens[59].OpenTilesUp.Add(3);
            //Screens[59].OpenTilesUp.Add(4);
            //Screens[59].OpenTilesUp.Add(5);
            //Screens[59].OpenTilesUp.Add(6);

            Screens[TowerOfMistElixirScreen].Directions.Add(Direction.Right);
            Screens[TowerOfMistElixirScreen].OpenTilesRight.Add(8);
            Screens[TowerOfMistElixirScreen].OpenTilesRight.Add(9);
            Screens[TowerOfMistElixirScreen].OpenTilesRight.Add(10);
            Screens[TowerOfMistElixirScreen].OpenTilesRight.Add(11);
            Screens[66].Directions.Add(Direction.Left);
            Screens[66].Directions.Add(Direction.Right);
            Screens[67].Directions.Add(Direction.Left);
            Screens[67].Directions.Add(Direction.Right);
            Screens[70].Directions.Add(Direction.Left);
            Screens[70].Directions.Add(Direction.Right);
            Screens[70].OpenTilesLeft.Add(8);
            Screens[70].OpenTilesLeft.Add(9);
            Screens[70].OpenTilesLeft.Add(10);
            Screens[70].OpenTilesLeft.Add(11);
            Screens[70].OpenTilesRight.Add(8);
            Screens[70].OpenTilesRight.Add(9);
            Screens[70].OpenTilesRight.Add(10);
            Screens[70].OpenTilesRight.Add(11);
            Screens[72].Directions.Add(Direction.Left);
            //Screens[72].Directions.Add(Direction.Right);
            Screens[72].Directions.Add(Direction.Up);
            Screens[72].OpenTilesLeft.Add(1);
            Screens[72].OpenTilesLeft.Add(2);
            Screens[72].OpenTilesLeft.Add(3);
            Screens[72].OpenTilesLeft.Add(4);
            Screens[72].OpenTilesRight.Add(8);
            Screens[72].OpenTilesRight.Add(9);
            Screens[72].OpenTilesRight.Add(10);
            Screens[72].OpenTilesRight.Add(11);
            Screens[72].OpenTilesUp.Add(1);
            Screens[75].Directions.Add(Direction.Left);
            Screens[75].Directions.Add(Direction.Right);
            Screens[75].OpenTilesLeft.Add(8);
            Screens[75].OpenTilesLeft.Add(9);
            Screens[75].OpenTilesLeft.Add(10);
            Screens[75].OpenTilesLeft.Add(11);
            Screens[75].OpenTilesRight.Add(8);
            Screens[75].OpenTilesRight.Add(9);
            Screens[75].OpenTilesRight.Add(10);
            Screens[75].OpenTilesRight.Add(11);
            Screens[BlackOnyxScreen].Directions.Add(Direction.Left);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(1);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(2);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(3);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(4);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(8);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(9);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(10);
            Screens[BlackOnyxScreen].OpenTilesLeft.Add(11);
            // without Update screens only: with them, ScreenReach works out the same from the updated tiles
            if (!GeneralOptions.UpdateScreens)
            {
                Screens[MasconTowerEndScreen].Directions.Add(Direction.Right);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(1);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(2);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(3);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(8);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(9);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(10);
                Screens[MasconTowerEndScreen].OpenTilesRight.Add(11);
            }
        }
    }
}
