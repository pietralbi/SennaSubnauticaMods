using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace SlotExtender.Configuration
{
    [Menu("Slot Extender", SaveOn = MenuAttribute.SaveEvents.ChangeValue | MenuAttribute.SaveEvents.SaveGame)]
    public class SEOptions : ConfigFile
    {
        public static SEOptions Instance { get; } = OptionsPanelHandler.RegisterModOptions<SEOptions>();

        [Slider(Label = "Extra player chip slots", Min = 0f, Max = 2f, DefaultValue = 2f, Format = "{0:F0}", Step = 1, Tooltip = "Requires a restart")]
        public int PlayerExtraChipSlots = 2;

#if BELOWZERO
        [Slider(Label = "Extra SeaTruck module slots", Min = 0f, Max = 8f, DefaultValue = 8f, Format = "{0:F0}", Step = 1, Tooltip = "Requires a restart")]
#else
        [Slider(Label = "Extra Seamoth module slots", Min = 0f, Max = 8f, DefaultValue = 8f, Format = "{0:F0}", Step = 1, Tooltip = "Requires a restart")]
#endif
        public int SeamothExtraModuleSlots = 8;

        [Slider(Label = "Extra Prawn module slots", Min = 0f, Max = 8f, DefaultValue = 8f, Format = "{0:F0}", Step = 1, Tooltip = "Requires a restart")]
        public int PrawnExtraModuleSlots = 8;

#if BELOWZERO
        [Keybind("Open vehicle upgrades")]
        public KeyCode UpgradeKey = KeyCode.T;

        [Keybind("Open Prawn storage")]
        public KeyCode StorageKey = KeyCode.R;

        [Keybind("Use module slot 6")]
        public KeyCode Slot6Key = KeyCode.Alpha6;

        [Keybind("Use module slot 7")]
        public KeyCode Slot7Key = KeyCode.Alpha7;

        [Keybind("Use module slot 8")]
        public KeyCode Slot8Key = KeyCode.Alpha8;

        [Keybind("Use module slot 9")]
        public KeyCode Slot9Key = KeyCode.Alpha9;

        [Keybind("Use module slot 10")]
        public KeyCode Slot10Key = KeyCode.Alpha0;

        [Keybind("Use module slot 11")]
        public KeyCode Slot11Key = KeyCode.Slash;

        [Keybind("Use module slot 12")]
        public KeyCode Slot12Key = KeyCode.Equals;
#endif

        [Choice(Label = "Text color", Options = new string[] { "Red", "Green", "Blue", "Yellow", "White", "Magenta", "Cyan", "Orange", "Lime", "Amethyst", "LightBlue" })]
        public string TextColor = "White";

#if SUBNAUTICA
        [Slider(Label = "Seamoth storage slots offset", Min = 0f, Max = 8f, DefaultValue = 4f, Format = "{0:F0}", Step = 1, Tooltip = "Requires a restart")]
#endif
        public int SeamothStorageSlotsOffset = 4;

        [Choice(Label = "Slot layout", Options = new string[] { "Grid", "Circle" }, Tooltip = "Requires a restart")]
        public string SlotLayout = "Circle";
    }
}
