#if BELOWZERO
using System.Reflection;
using System.Reflection.Emit;
using System.Collections.Generic;
using System;
using Common;
using HarmonyLib;

namespace SlotExtender.Patches
{
    [HarmonyPatch(typeof(SeaTruckUpgrades), "Awake")]
    internal static class SeaTruckUpgrades_Awake_Patch
    {
        private static readonly FieldInfo SlotIDsField = AccessTools.Field(typeof(SeaTruckUpgrades), "slotIDs");

        [HarmonyPrefix]
        private static void Prefix()
        {
            // Do not share our canonical array with other mods or the game's lifecycle.
            SlotIDsField.SetValue(null, (string[])SlotHelper.SessionSeaTruckSlotIDs.Clone());
        }

        [HarmonyPostfix]
        private static void Postfix(SeaTruckUpgrades __instance)
        {
            __instance.gameObject.EnsureComponent<SeaTruckSlotExtenderControl>();
            SNLogger.Debug($"Component added in SeaTruckUpgrades.Awake -> Postfix Patch. ID: {__instance.GetInstanceID()}");
        }
    }

    // Use the configured array in game code as well as Nautilus. Replacing a
    // readonly field alone does not reliably update already compiled readers.
    [HarmonyPatch]
    internal static class SeaTruckSlotReads_Patch
    {
        private static readonly FieldInfo SlotIDsField = AccessTools.Field(typeof(SeaTruckUpgrades), "slotIDs");

        private static IEnumerable<MethodBase> TargetMethods()
        {
            Type patcher = typeof(Nautilus.Handlers.OptionsPanelHandler).Assembly.GetType("Nautilus.Patchers.VehicleUpgradesPatcher", true);
            foreach (MethodBase method in FindSlotReaders(typeof(SeaTruckUpgrades)))
                yield return method;
            foreach (MethodBase method in FindSlotReaders(patcher))
                yield return method;
        }

        private static IEnumerable<MethodBase> FindSlotReaders(Type type)
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (method.GetMethodBody() == null) continue;
                foreach (CodeInstruction instruction in PatchProcessor.GetOriginalInstructions(method))
                {
                    if (instruction.opcode == OpCodes.Ldsfld && Equals(instruction.operand, SlotIDsField))
                    {
                        yield return method;
                        break;
                    }
                }
            }
            foreach (Type nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
                foreach (MethodBase method in FindSlotReaders(nested))
                    yield return method;
        }

        private static string[] GetSlotIDs() => SlotHelper.SessionSeaTruckSlotIDs;

        [HarmonyPriority(Priority.Last)]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                // InferiusQoL also redirects these reads. Run after its transpiler
                // and redirect that intermediate field to the same configured list.
                FieldInfo field = instruction.operand as FieldInfo;
                bool compatibilityField = field != null && field.Name == "SlotIDs"
                    && field.DeclaringType.FullName == "InferiusQoL.Features.SeatruckCharging.SeatruckSlotCompatibility";
                if (instruction.opcode == OpCodes.Ldsfld && (Equals(field, SlotIDsField) || compatibilityField))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = AccessTools.Method(typeof(SeaTruckSlotReads_Patch), nameof(GetSlotIDs));
                }
                yield return instruction;
            }
        }
    }

    [HarmonyPatch]
    internal static class SeaTruckConfiguredSlots_Patch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(SeaTruckUpgrades), "OnProtoDeserializeObjectTree");
            yield return AccessTools.Method(typeof(SeaTruckUpgrades), "Start");
        }

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(SeaTruckUpgrades __instance)
        {
            // RestoreEquipment clears the equipment dictionary and reconstructs it
            // from saved entries. Older saves can contain only occupied slots.
            // AddSlots preserves occupied slots and creates the missing empty ones.
            __instance.modules.AddSlots(SlotHelper.SessionSeaTruckSlotIDs);
            SNLogger.Log($"Seatruck configured slots ensured: {SlotHelper.SessionSeaTruckSlotIDs.Length}.");
        }
    }
}
#endif

