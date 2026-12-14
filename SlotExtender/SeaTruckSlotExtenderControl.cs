#if BELOWZERO
using SlotExtender.Configuration;
using UnityEngine;

namespace SlotExtender
{
    internal sealed class SeaTruckSlotExtenderControl : MonoBehaviour
    {
        private SeaTruckUpgrades upgrades;
        private SeaTruckMotor motor;
        private PDA pda;
        private bool isActive;

        private void Awake()
        {
            upgrades = GetComponent<SeaTruckUpgrades>();
            motor = upgrades != null ? upgrades.motor : GetComponent<SeaTruckMotor>();
        }

        private void Start()
        {
            pda = Player.main != null ? Player.main.GetPDA() : null;
            isActive = motor != null && motor.IsPiloted();
        }

        private void OnPilotBegin()
        {
            isActive = true;
        }

        private void OnPilotEnd()
        {
            isActive = false;
        }

        private void Update()
        {
            if (!isActive || upgrades == null || motor == null || !motor.IsPiloted() || pda == null || Main.isConsoleActive || Main.isKeyBindigsUpdate)
                return;

            if (SEInput.GetUpgradeDown())
            {
                if (pda.isOpen)
                    pda.Close();
                else
                    upgrades.upgradesInput.OpenFromExternal();
                return;
            }

            int slot = GetPressedSlot();
            if (slot >= 0)
            {
                if (pda.isOpen)
                    pda.Close();
                else
                    ((IQuickSlots)upgrades).SlotKeyDown(slot);
            }
        }

        private static int GetPressedSlot()
        {
            if (GameInput.GetButtonDown(GameInput.Button.Slot1)) return 0;
            if (GameInput.GetButtonDown(GameInput.Button.Slot2)) return 1;
            if (GameInput.GetButtonDown(GameInput.Button.Slot3)) return 2;
            if (GameInput.GetButtonDown(GameInput.Button.Slot4)) return 3;
            if (GameInput.GetButtonDown(GameInput.Button.Slot5)) return 4;
            if (SEInput.GetExtendedSlotDown(5)) return 5;
            if (SEInput.GetExtendedSlotDown(6)) return 6;
            if (SEInput.GetExtendedSlotDown(7)) return 7;
            if (SEInput.GetExtendedSlotDown(8)) return 8;
            if (SEInput.GetExtendedSlotDown(9)) return 9;
            if (SEInput.GetExtendedSlotDown(10)) return 10;
            if (SEInput.GetExtendedSlotDown(11)) return 11;
            return -1;
        }
    }
}
#endif
