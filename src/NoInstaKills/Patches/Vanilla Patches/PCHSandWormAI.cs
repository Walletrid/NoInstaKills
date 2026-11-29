using GameNetcodeStuff;
using HarmonyLib;
using NoInstaKills.CustomData;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHSandWormAI
{
    // Stopping Earth Leviathans from damaging you multiple times

    [HarmonyPatch(typeof(SandWormAI), "EatPlayer", typeof(PlayerControllerB))]
    internal static class SandWormAIEatPlayerPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(SandWormAI __instance, PlayerControllerB playerScript)
        {
            CDSandWormAI customData = __instance.GetTableCdSandWormAI();

            if (customData.EatenOnce)
            {
                if (NoInstaKillsConfig.DebugLogs.Value)
                    Plugin.Log.LogDebug("EARTH LEVIATHAN - Stopping an earth leviathan from doing double, triple, or infinitiple damage");
                return false;
            }

            customData.EatenOnce = true;
            return true;
        }
    }

    [HarmonyPatch(typeof(SandWormAI), "SetInGround")]
    internal static class SandWormAISetInGroundPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SandWormAI __instance)
        {
            CDSandWormAI customData = __instance.GetTableCdSandWormAI();

            customData.EatenOnce = false;
        }
    }
}
