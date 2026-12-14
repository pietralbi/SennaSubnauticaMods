using System;
using System.Reflection;
using Common;
using Nautilus.Handlers;
#if SUBNAUTICA
using UnityEngine.InputSystem;
#endif

namespace SlotExtender.Configuration
{
    internal static class SEInput
    {
        private const string Category = "Slot Extender";
        private const string Language = "English";

        private static bool isRegistered;

#if SUBNAUTICA
        internal static GameInput.Button Upgrade { get; private set; }
        internal static GameInput.Button Storage { get; private set; }
        internal static GameInput.Button Slot6 { get; private set; }
        internal static GameInput.Button Slot7 { get; private set; }
        internal static GameInput.Button Slot8 { get; private set; }
        internal static GameInput.Button Slot9 { get; private set; }
        internal static GameInput.Button Slot10 { get; private set; }
        internal static GameInput.Button Slot11 { get; private set; }
        internal static GameInput.Button Slot12 { get; private set; }
#endif

        internal static void Register()
        {
            if (isRegistered)
                return;

#if SUBNAUTICA
            Upgrade = RegisterButton("SlotExtenderUpgrade", "Upgrade", "Access upgrades from inside a vehicle.", "<Keyboard>/t");
            Storage = RegisterButton("SlotExtenderStorage", "Storage", "Access exosuit storage from inside.", "<Keyboard>/r");
            Slot6 = RegisterButton("SlotExtenderSlot6", "Slot 6", "Use slot 6.", "<Keyboard>/6");
            Slot7 = RegisterButton("SlotExtenderSlot7", "Slot 7", "Use slot 7.", "<Keyboard>/7");
            Slot8 = RegisterButton("SlotExtenderSlot8", "Slot 8", "Use slot 8.", "<Keyboard>/8");
            Slot9 = RegisterButton("SlotExtenderSlot9", "Slot 9", "Use slot 9.", "<Keyboard>/9");
            Slot10 = RegisterButton("SlotExtenderSlot10", "Slot 10", "Use slot 10.", "<Keyboard>/0");
            Slot11 = RegisterButton("SlotExtenderSlot11", "Slot 11", "Use slot 11.", "<Keyboard>/slash");
            Slot12 = RegisterButton("SlotExtenderSlot12", "Slot 12", "Use slot 12.", "<Keyboard>/equals");
#endif

            isRegistered = true;
        }

#if SUBNAUTICA
        private static GameInput.Button RegisterButton(string name, string displayName, string tooltip, string primaryBinding)
        {
            EnumBuilder<GameInput.Button> builder = EnumHandler.AddEntry<GameInput.Button>(name, Assembly.GetExecutingAssembly());
            if (builder == null)
            {
                try
                {
                    return (GameInput.Button)Enum.Parse(typeof(GameInput.Button), name);
                }
                catch (Exception ex)
                {
                    SNLogger.Error($"Failed to reuse existing GameInput button '{name}': {ex}");
                    throw;
                }
            }

            return builder
                .CreateInput(displayName, tooltip, Language, InputActionType.Button)
                .WithKeyboardBinding(primaryBinding, string.Empty)
                .WithCategory(Category)
                .SetBindable(GameInput.Device.Keyboard)
                .AvoidConflicts(GameInput.Device.Keyboard)
                .Value;
        }
#endif

        internal static bool GetUpgradeDown()
        {
#if BELOWZERO
            return UnityEngine.Input.GetKeyDown(SEOptions.Instance.UpgradeKey);
#else
            return GameInput.GetButtonDown(Upgrade);
#endif
        }

        internal static bool GetStorageDown()
        {
#if BELOWZERO
            return UnityEngine.Input.GetKeyDown(SEOptions.Instance.StorageKey);
#else
            return GameInput.GetButtonDown(Storage);
#endif
        }

        internal static bool GetExtendedSlotDown(int slotID)
        {
#if BELOWZERO
            UnityEngine.KeyCode key;
            switch (slotID)
            {
                case 5: key = SEOptions.Instance.Slot6Key; break;
                case 6: key = SEOptions.Instance.Slot7Key; break;
                case 7: key = SEOptions.Instance.Slot8Key; break;
                case 8: key = SEOptions.Instance.Slot9Key; break;
                case 9: key = SEOptions.Instance.Slot10Key; break;
                case 10: key = SEOptions.Instance.Slot11Key; break;
                case 11: key = SEOptions.Instance.Slot12Key; break;
                default: return false;
            }
            return UnityEngine.Input.GetKeyDown(key);
#else
            switch (slotID)
            {
                case 5: return GameInput.GetButtonDown(Slot6);
                case 6: return GameInput.GetButtonDown(Slot7);
                case 7: return GameInput.GetButtonDown(Slot8);
                case 8: return GameInput.GetButtonDown(Slot9);
                case 9: return GameInput.GetButtonDown(Slot10);
                case 10: return GameInput.GetButtonDown(Slot11);
                case 11: return GameInput.GetButtonDown(Slot12);
                default: return false;
            }
#endif
        }
    }
}
