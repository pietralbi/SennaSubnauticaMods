using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;

namespace LoadDepthWarningFix
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
#if BELOWZERO
    [BepInProcess("SubnauticaZero.exe")]
#else
    [BepInProcess("Subnautica.exe")]
#endif
    internal sealed class Plugin : BaseUnityPlugin
    {
        private const string PluginGuid = "com.senna.loaddepthwarningfix";
        private const string PluginName = "Load Depth Warning Fix";
        private const string PluginVersion = "1.0.0";

        private void Awake()
        {
            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, PluginGuid);
            Logger.LogInfo("Loaded");
        }

        [HarmonyPatch(typeof(RebreatherDepthWarnings), "Update")]
        private static class RebreatherDepthWarningsUpdatePatch
        {
            private static readonly ConditionalWeakTable<RebreatherDepthWarnings, InitializationMarker> Initialized =
                new ConditionalWeakTable<RebreatherDepthWarnings, InitializationMarker>();

            private static bool Prefix(RebreatherDepthWarnings __instance, ref float ___wasAtDepth)
            {
                if (Initialized.TryGetValue(__instance, out _))
                {
                    return true;
                }

                Player player = Player.main;
                if (player == null)
                {
                    return false;
                }

                Initialized.Add(__instance, new InitializationMarker());
                ___wasAtDepth = player.GetDepth();

                // The vanilla field starts at zero, so loading underwater looks like
                // a new 100/200 m crossing before saved equipment is restored.
                // Establish the current depth first and let later crossings run normally.
                return false;
            }

            private sealed class InitializationMarker
            {
            }
        }
    }
}
