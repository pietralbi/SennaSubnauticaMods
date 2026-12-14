using System.Collections.Generic;
using SlotExtender.Configuration;
using Common;
using UnityEngine;
using System.Diagnostics;

namespace SlotExtender
{
    public static class SlotHelper
    {
        public static string[] SessionSeamothSlotIDs { get; private set; }
        public static string[] SessionExosuitSlotIDs { get; private set; }
#if BELOWZERO
        public static string[] SessionSeaTruckSlotIDs { get; private set; }
#endif
        public static string[] NewChipSlotIDs { get; private set; }

        public static SlotPosLayout SessionSlotPosLayout = SEConfig.SLOT_LAYOUT == SlotLayout.Grid ? new SlotPosGrid() : (SlotPosLayout)new SlotPosCircle();

        public static Vector2[] SlotPos => SessionSlotPosLayout.SlotPos;
        public static Vector2[] ArmSlotPos => SessionSlotPosLayout.ArmSlotPos;
        public static Vector2 VehicleImgPos => SessionSlotPosLayout.VehicleImgPos;

        public static Vector2[] ChipSlotPos => new Vector2[2]
        {
            new Vector2(-136.5f, 184), // chip slot 3 - left
            new Vector2(136.5f, 184)  // chip slot 4 - right
        };

        public static Dictionary<string, SlotData> ALLSLOTS = new Dictionary<string, SlotData>();

        public static readonly Dictionary<SlotName, string> slotStringCache = new Dictionary<SlotName, string>()
        {
            { SlotName.Chip1,  "Chip1"  },
            { SlotName.Chip2,  "Chip2"  },
            { SlotName.Chip3,  "Chip3"  },
            { SlotName.Chip4,  "Chip4"  },

            { SlotName.ExosuitModule1,  "ExosuitModule1"  },
            { SlotName.ExosuitModule2,  "ExosuitModule2"  },
            { SlotName.ExosuitModule3,  "ExosuitModule3"  },
            { SlotName.ExosuitModule4,  "ExosuitModule4"  },
            { SlotName.ExosuitModule5,  "ExosuitModule5"  },
            { SlotName.ExosuitModule6,  "ExosuitModule6"  },
            { SlotName.ExosuitModule7,  "ExosuitModule7"  },
            { SlotName.ExosuitModule8,  "ExosuitModule8"  },
            { SlotName.ExosuitModule9,  "ExosuitModule9"  },
            { SlotName.ExosuitModule10, "ExosuitModule10" },
            { SlotName.ExosuitModule11, "ExosuitModule11" },
            { SlotName.ExosuitModule12, "ExosuitModule12" },
            { SlotName.ExosuitArmLeft,  "ExosuitArmLeft"  },
            { SlotName.ExosuitArmRight, "ExosuitArmRight" },

            { SlotName.SeamothModule1,  "SeamothModule1"  },
            { SlotName.SeamothModule2,  "SeamothModule2"  },
            { SlotName.SeamothModule3,  "SeamothModule3"  },
            { SlotName.SeamothModule4,  "SeamothModule4"  },
            { SlotName.SeamothModule5,  "SeamothModule5"  },
            { SlotName.SeamothModule6,  "SeamothModule6"  },
            { SlotName.SeamothModule7,  "SeamothModule7"  },
            { SlotName.SeamothModule8,  "SeamothModule8"  },
            { SlotName.SeamothModule9,  "SeamothModule9"  },
            { SlotName.SeamothModule10, "SeamothModule10" },
            { SlotName.SeamothModule11, "SeamothModule11" },
            { SlotName.SeamothModule12, "SeamothModule12" },
#if BELOWZERO
            { SlotName.SeaTruckModule1,  "SeaTruckModule1"  },
            { SlotName.SeaTruckModule2,  "SeaTruckModule2"  },
            { SlotName.SeaTruckModule3,  "SeaTruckModule3"  },
            { SlotName.SeaTruckModule4,  "SeaTruckModule4"  },
            { SlotName.SeaTruckModule5,  "SeaTruckModule5"  },
            { SlotName.SeaTruckModule6,  "SeaTruckModule6"  },
            { SlotName.SeaTruckModule7,  "SeaTruckModule7"  },
            { SlotName.SeaTruckModule8,  "SeaTruckModule8"  },
            { SlotName.SeaTruckModule9,  "SeaTruckModule9"  },
            { SlotName.SeaTruckModule10, "SeaTruckModule10" },
            { SlotName.SeaTruckModule11, "SeaTruckModule11" },
            { SlotName.SeaTruckModule12, "SeaTruckModule12" },
#endif
        };

        public static List<SlotData> NewChipSlots = new List<SlotData>()
        {
            new SlotData(slotStringCache[SlotName.Chip3], SlotConfigID.Chip, ChipSlotPos[0], SlotType.CloneChip),
            new SlotData(slotStringCache[SlotName.Chip4], SlotConfigID.Chip, ChipSlotPos[1], SlotType.CloneChip),
        };

        public static List<SlotData> SessionNewChipSlots = new List<SlotData>();

        public static List<SlotData> SessionSeamothSlots = CreateBaseSeamothSlots();

        public static readonly List<SlotData> NewSeamothSlots = new List<SlotData>()
        {
            new SlotData(slotStringCache[SlotName.SeamothModule5], SlotConfigID.Slot_5, SlotPos[4], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule6], SlotConfigID.Slot_6, SlotPos[5], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule7], SlotConfigID.Slot_7, SlotPos[6], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule8], SlotConfigID.Slot_8, SlotPos[7], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule9], SlotConfigID.Slot_9, SlotPos[8], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule10], SlotConfigID.Slot_10, SlotPos[9], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule11], SlotConfigID.Slot_11, SlotPos[10], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeamothModule12], SlotConfigID.Slot_12, SlotPos[11], SlotType.CloneNormal)
        };

#if BELOWZERO
        public static List<SlotData> SessionSeaTruckSlots = CreateBaseSeaTruckSlots();

        public static readonly List<SlotData> NewSeaTruckSlots = new List<SlotData>()
        {
            new SlotData(slotStringCache[SlotName.SeaTruckModule5], SlotConfigID.Slot_5, SlotPos[4], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule6], SlotConfigID.Slot_6, SlotPos[5], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule7], SlotConfigID.Slot_7, SlotPos[6], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule8], SlotConfigID.Slot_8, SlotPos[7], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule9], SlotConfigID.Slot_9, SlotPos[8], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule10], SlotConfigID.Slot_10, SlotPos[9], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule11], SlotConfigID.Slot_11, SlotPos[10], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.SeaTruckModule12], SlotConfigID.Slot_12, SlotPos[11], SlotType.CloneNormal)
        };
#endif

        public static List<SlotData> SessionExosuitSlots = CreateBaseExosuitSlots();

        public static readonly List<SlotData> NewExosuitSlots = new List<SlotData>()
        {
            new SlotData(slotStringCache[SlotName.ExosuitModule5], SlotConfigID.Slot_5, SlotPos[4], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule6], SlotConfigID.Slot_6, SlotPos[5], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule7], SlotConfigID.Slot_7, SlotPos[6], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule8], SlotConfigID.Slot_8, SlotPos[7], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule9], SlotConfigID.Slot_9, SlotPos[8], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule10], SlotConfigID.Slot_10, SlotPos[9], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule11], SlotConfigID.Slot_11, SlotPos[10], SlotType.CloneNormal),
            new SlotData(slotStringCache[SlotName.ExosuitModule12], SlotConfigID.Slot_12, SlotPos[11], SlotType.CloneNormal)
        };

        private static List<SlotData> CreateBaseSeamothSlots()
        {
            return new List<SlotData>()
            {
                new SlotData(slotStringCache[SlotName.SeamothModule1], SlotConfigID.Slot_1, SlotPos[0], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeamothModule2], SlotConfigID.Slot_2, SlotPos[1], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeamothModule3], SlotConfigID.Slot_3, SlotPos[2], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeamothModule4], SlotConfigID.Slot_4, SlotPos[3], SlotType.OriginalNormal),
            };
        }

#if BELOWZERO
        private static List<SlotData> CreateBaseSeaTruckSlots()
        {
            return new List<SlotData>()
            {
                new SlotData(slotStringCache[SlotName.SeaTruckModule1], SlotConfigID.Slot_1, SlotPos[0], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeaTruckModule2], SlotConfigID.Slot_2, SlotPos[1], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeaTruckModule3], SlotConfigID.Slot_3, SlotPos[2], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.SeaTruckModule4], SlotConfigID.Slot_4, SlotPos[3], SlotType.OriginalNormal)
            };
        }
#endif

        private static List<SlotData> CreateBaseExosuitSlots()
        {
            return new List<SlotData>()
            {
                new SlotData(slotStringCache[SlotName.ExosuitArmLeft], SlotConfigID.ExosuitArmLeft, ArmSlotPos[0], SlotType.OriginalArmLeft),
                new SlotData(slotStringCache[SlotName.ExosuitArmRight], SlotConfigID.ExosuitArmRight, ArmSlotPos[1], SlotType.OriginalArmRight),
                new SlotData(slotStringCache[SlotName.ExosuitModule1], SlotConfigID.Slot_1, SlotPos[0], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.ExosuitModule2], SlotConfigID.Slot_2, SlotPos[1], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.ExosuitModule3], SlotConfigID.Slot_3, SlotPos[2], SlotType.OriginalNormal),
                new SlotData(slotStringCache[SlotName.ExosuitModule4], SlotConfigID.Slot_4, SlotPos[3], SlotType.OriginalNormal)
            };
        }

        public static IEnumerable<string> SessionNewSeamothSlotIDs
        {
            get
            {
                foreach (SlotData slotData in SessionSeamothSlots)
                {
                    if (slotData.SlotType != SlotType.OriginalNormal)
                    {
                        yield return slotData.SlotID;
                    }
                }
            }
        }

        public static IEnumerable<string> SessionNewExosuitSlotIDs
        {
            get
            {
                foreach (SlotData slotData in SessionExosuitSlots)
                {
                    if (slotData.SlotType == SlotType.CloneNormal)
                    {
                        yield return slotData.SlotID;
                    }
                }
            }
        }

        public static void InitSlotIDs()
        {
            SessionNewChipSlots.Clear();
            SessionSeamothSlots = CreateBaseSeamothSlots();
            SessionExosuitSlots = CreateBaseExosuitSlots();
#if BELOWZERO
            SessionSeaTruckSlots = CreateBaseSeaTruckSlots();
#endif

            for (int i = 0; i < SEConfig.PLAYER_EXTRA_CHIP_SLOTS; i++)
            {
                SessionNewChipSlots.Add(NewChipSlots[i]);
            }

            for (int i = 0; i < SEConfig.SEAMOTH_EXTRA_SLOTS; i++)
            {
#if BELOWZERO
                SessionSeaTruckSlots.Add(NewSeaTruckSlots[i]);
#else
                SessionSeamothSlots.Add(NewSeamothSlots[i]);
#endif
            }

            for (int i = 0; i < SEConfig.EXOSUIT_EXTRA_SLOTS; i++)
            {
                SessionExosuitSlots.Add(NewExosuitSlots[i]);
            }

            NewChipSlotIDs = new string[SessionNewChipSlots.Count];

            for (int i = 0; i < NewChipSlotIDs.Length; i++)
            {
                NewChipSlotIDs[i] = SessionNewChipSlots[i].SlotID;
            }
            
            SessionSeamothSlotIDs = new string[SessionSeamothSlots.Count];

            for (int i = 0; i < SessionSeamothSlotIDs.Length; i++)
            {
                SessionSeamothSlotIDs[i] = SessionSeamothSlots[i].SlotID;
            }

            SessionExosuitSlotIDs = new string[SessionExosuitSlots.Count];

            for (int i = 0; i < SessionExosuitSlotIDs.Length; i++)
            {
                SessionExosuitSlotIDs[i] = SessionExosuitSlots[i].SlotID;
            }

#if BELOWZERO
            SessionSeaTruckSlotIDs = new string[SessionSeaTruckSlots.Count];
            for (int i = 0; i < SessionSeaTruckSlotIDs.Length; i++)
            {
                SessionSeaTruckSlotIDs[i] = SessionSeaTruckSlots[i].SlotID;
            }
#endif

        }

        public static void ExpandSlotMapping()
        {
            foreach (SlotData slotData in SessionNewChipSlots)
            {
                Equipment.slotMapping.Add(slotData.SlotID, EquipmentType.Chip);
            }

            foreach (SlotData slotData in SessionSeamothSlots)
            {
                switch (slotData.SlotType)
                {
                    case SlotType.CloneNormal:
                        Equipment.slotMapping.Add(slotData.SlotID, EquipmentType.SeamothModule);
                        break;
                }
            }

#if BELOWZERO
            foreach (SlotData slotData in SessionSeaTruckSlots)
            {
                if (slotData.SlotType == SlotType.CloneNormal)
                {
                    Equipment.slotMapping.Add(slotData.SlotID, EquipmentType.SeaTruckModule);
                }
            }
#endif

            foreach (SlotData slotData in SessionExosuitSlots)
            {
                if (slotData.SlotType == SlotType.CloneNormal)
                {
                    Equipment.slotMapping.Add(slotData.SlotID, EquipmentType.ExosuitModule);
                }
            }

            SNLogger.Log("Equipment slot mapping patched.");
            DebugEquipmentSlotMapping();
        }

        public static bool IsExtendedSeamothSlot(string slotName)
        {             
            foreach (string slot in SessionNewSeamothSlotIDs)
            {
                if (slotName.Equals(slot))
                    return true;
            }           

            return false;
        }

        public static void InitSessionAllSlots()
        {
            ALLSLOTS.Clear();

            foreach (SlotData slotData in SessionSeamothSlots)
            {
                SEConfig.SLOTKEYBINDINGS.TryGetValue(slotData.SlotConfigID, out string result);
                slotData.KeyCodeName = result ?? string.Empty;
                ALLSLOTS.Add(slotData.SlotID, slotData);
            }

#if BELOWZERO
            foreach (SlotData slotData in SessionSeaTruckSlots)
            {
                SEConfig.SLOTKEYBINDINGS.TryGetValue(slotData.SlotConfigID, out string result);
                slotData.KeyCodeName = result ?? string.Empty;
                ALLSLOTS.Add(slotData.SlotID, slotData);
            }
#endif

            foreach (SlotData slotData in SessionExosuitSlots)
            {
                SEConfig.SLOTKEYBINDINGS.TryGetValue(slotData.SlotConfigID, out string result);
                slotData.KeyCodeName = result ?? string.Empty;
                ALLSLOTS.Add(slotData.SlotID, slotData);
            }

            DebugAllSlots();
        }
        

        public static int GetSeamothSlotInt(SlotConfigID slotID)
        {
            for (int i = 0; i < SessionSeamothSlots.Count; i++)
            {
                if (SessionSeamothSlots[i].SlotConfigID == slotID)
                {
                    return i;
                }
            }

            return -1;
        }


        public static void ALLSLOTS_Update()
        {
            foreach (KeyValuePair<string, SlotData> kvp in ALLSLOTS)
            {
                SEConfig.SLOTKEYBINDINGS.TryGetValue(kvp.Value.SlotConfigID, out string result);
                kvp.Value.KeyCodeName = result ?? string.Empty;
            }
        }

        [Conditional("TRACE")]
        private static void DebugAllSlots()
        {
            SNLogger.Debug("Listing Dictionary: ALLSLOTS...");

            foreach (KeyValuePair<string, SlotData> kvp in ALLSLOTS)
            {
                SNLogger.Debug(
                    $"SlotID: {kvp.Value.SlotID}" +
                    $", InternalSlotID: {kvp.Value.SlotConfigIDName}" +
                    $", SlotPOS: {kvp.Value.SlotPos}" +
                    $", SlotType: {kvp.Value.SlotType}" +
                    $", KeyCodeName: {kvp.Value.KeyCodeName}");
            }
        }

        [Conditional("TRACE")]
        private static void DebugEquipmentSlotMapping()
        {
            SNLogger.Debug("Listing Equipment SlotMapping...");

            foreach (KeyValuePair<string, EquipmentType> kvp in Equipment.slotMapping)
            {
                SNLogger.Debug($"Slot: {kvp.Key}, EquipmentType: {kvp.Value}");
            }
        }
    }
}
