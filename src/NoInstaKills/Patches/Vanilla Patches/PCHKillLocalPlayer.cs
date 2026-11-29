using GameNetcodeStuff;
using HarmonyLib;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHKillLocalPlayer
{
    //KillPlanes to always insta-kill

    [HarmonyPatch(typeof(KillLocalPlayer), "KillPlayer", typeof(PlayerControllerB))]
    internal static class KillLocalPlayerKillPlayerPatch
    {
        [HarmonyPrefix]
        private static void Prefix(KillLocalPlayer __instance, PlayerControllerB playerWhoTriggered)
        {
            MainKillPlayerPatch.ForceDeath = true;
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("KILL PLANE - Damage by kill plane. Forcing patch to not activate.");
        }
    }
}
