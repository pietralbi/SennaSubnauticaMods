using UnityEngine;
using UWE;
using SlotExtender.Configuration;
using Common;
using System.Collections;

namespace SlotExtender
{
    public class SlotExtenderControl : MonoBehaviour
    {
        public SlotExtenderControl Instance { get; private set; }
        private Vehicle ThisVehicle;        
        private PDA PdaMain;
        internal bool isActive = false;        

        internal void Awake()
        {
            // set this SlotExtender instance
            Instance = this;

#if SUBNAUTICA
            if (gameObject.GetComponent<SeaMoth>())
            {
                // set this Vehicle to SeaMoth
                ThisVehicle = GetComponent<SeaMoth>();
            }
            else
#endif
            if (gameObject.GetComponent<Exosuit>())
            {
                // set this Vehicle to Exosuit
                ThisVehicle = Instance.GetComponent<Exosuit>();
            }                     
        }

        internal void Start()
        {
            // get and set PDA
            PdaMain = Player.main.GetPDA();

            // forced triggering the uGUI_Equipment constructor for start patching
            PdaMain.Open();
            PdaMain.Close();

            // adding and start a handler to check the player mode if changed
            Player.main.playerModeChanged.AddHandler(this, new Event<Player.Mode>.HandleFunction(OnPlayerModeChanged));

            isActive = Player.main.currentMountedVehicle == ThisVehicle ? true : false;

            SNLogger.Log($"Broadcasting message: 'WakeUp', Vehicle Name: {ThisVehicle.name}, Instance ID: {ThisVehicle.GetInstanceID()}");

            gameObject.BroadcastMessage("WakeUp", SendMessageOptions.DontRequireReceiver);
        }        

        internal void OnPlayerModeChanged(Player.Mode newMode)
        {
            if (newMode == Player.Mode.LockedPiloting)
            {
                // Player is in one of the vehicles but at this point Player.main.currentMountedVehicle is null.
                // therefore starting a coroutine while currentMountedVehicle is not null.
                StartCoroutine(WaitForPlayerModeChangeFinished(newMode));
            }
            else
            {
                // Player not in any Vehicle: this Slot Extender now disabled
                isActive = false;
            }                        
        }

        private IEnumerator WaitForPlayerModeChangeFinished(Player.Mode newMode)
        {            
            while (Player.main.currentMountedVehicle == null)
            {                
                yield return null;
            }
                                     
            if (Player.main.currentMountedVehicle == ThisVehicle)
            {
                // Player in this Vehicle: this Slot Extender now enabled
                isActive = true;
            }
            else
            {
                // Player not in this Vehicle: this Slot Extender now disabled
                isActive = false;
            }

            yield break;
        }

        internal void Update()
        {
            if (!isActive)
                return; // Slot Extender not active. Exit method.

            if (Main.isConsoleActive)
                return; // Input console active. Exit method.
            
            if (Main.isKeyBindigsUpdate)
                return; // Keybindings changed and updating in progress. Exit method.

            // Safety check
            if (!IsPlayerInVehicle())
                return; // Player not in any vehicle. Exit method.

            if (SEInput.GetUpgradeDown())
            {
                if (PdaMain.isOpen)
                {
                    PdaMain.Close();
                    return;
                }                    
                else // Is Closed
                {
                    ThisVehicle.upgradesInput.OpenFromExternal();
                    return;
                }
            }
            else if (SEInput.GetStorageDown())
            {
                if (ThisVehicle.GetType() != typeof(Exosuit))
                    return;
                if (PdaMain.isOpen)
                {
                    PdaMain.Close();
                    return;
                }
                else
                {
#if BELOWZERO
                    ThisVehicle.GetComponent<Exosuit>().storageContainer.Open(Player.main.transform);
#else
                    ThisVehicle.GetComponent<Exosuit>().storageContainer.Open();
#endif
                    return;
                }
            }
            else if (GameInput.GetButtonDown(GameInput.Button.Slot1))
            {
                TryUseSlotItem(0);
                return;
            }
            else if (GameInput.GetButtonDown(GameInput.Button.Slot2))
            {
                TryUseSlotItem(1);
                return;
            }
            else if (GameInput.GetButtonDown(GameInput.Button.Slot3))
            {
                TryUseSlotItem(2);
                return;
            }
            else if (GameInput.GetButtonDown(GameInput.Button.Slot4))
            {
                TryUseSlotItem(3);
                return;
            }
            else if (GameInput.GetButtonDown(GameInput.Button.Slot5))
            {
                TryUseSlotItem(4);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(5))
            {
                TryUseSlotItem(5);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(6))
            {
                TryUseSlotItem(6);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(7))
            {
                TryUseSlotItem(7);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(8))
            {
                TryUseSlotItem(8);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(9))
            {
                TryUseSlotItem(9);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(10))
            {
                TryUseSlotItem(10);
                return;
            }
            else if (SEInput.GetExtendedSlotDown(11))
            {
                TryUseSlotItem(11);
                return;
            }
        }        

        public void OnDestroy()
        {
            // removing unused handler from memory
            Player.main.playerModeChanged.RemoveHandler(this, OnPlayerModeChanged);

            // destroying this SlotExtender instance
            Destroy(Instance);
        }

        public void TryUseSlotItem(int slotID)
        {
            if (PdaMain.isOpen)
            {
                PdaMain.Close();
                return;
            }

#if SUBNAUTICA
            if (ThisVehicle.GetType() == typeof(SeaMoth))
            {
                if (ThisVehicle.GetSlotBinding(slotID) == TechType.VehicleStorageModule)
                {
                    int slot = slotID > 3 ? slotID - SEConfig.STORAGE_SLOTS_OFFSET : slotID;
                    ThisVehicle.GetComponent<SeaMoth>().storageInputs[slot].OpenFromExternal();
                    return;
                }
            }
            else
#endif
            if (ThisVehicle.GetType() == typeof(Exosuit))
            {
                Exosuit exosuit = ThisVehicle.GetComponent<Exosuit>();
                int moduleSlotID = slotID + 2;

                if (exosuit != null && exosuit.GetSlotBinding(moduleSlotID) == TechType.VehicleStorageModule)
                {
#if BELOWZERO
                    exosuit.storageContainer.Open(Player.main.transform);
#else
                    exosuit.storageContainer.Open();
#endif
                    return;
                }

                if (slotID > 3)
                {
                    ThisVehicle.SendMessage("SlotKeyDown", slotID);
                    return;
                }
            }

            if (slotID > 5)
            {
                ThisVehicle.SendMessage("SlotKeyDown", slotID);
            }
        }

        public bool IsPlayerInVehicle()
        {
#if BELOWZERO
            return Player.main && Player.main.inExosuit;
#else
            return Player.main && (Player.main.inSeamoth || Player.main.inExosuit);
#endif
        }
    }
}
