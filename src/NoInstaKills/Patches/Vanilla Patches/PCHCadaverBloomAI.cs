using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHCadaverBloomAI
{
    //Blooming from Cadaver infection to always insta-kill

    [HarmonyPatch(typeof(CadaverBloomAI), "BurstForth", typeof(PlayerControllerB), typeof(bool), typeof(Vector3), typeof(Vector3))]
    internal static class CadaverBloomAIBurstForthPatch
    {
        [HarmonyPrefix]
        private static void Prefix(CadaverBloomAI __instance, PlayerControllerB player, bool kill, Vector3 burstPosition, Vector3 burstRotation)
        {
            MainKillPlayerPatch.ForceDeath = true;
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("CADAVER BLOOM - Damage by blooming from Cadaver infection. Forcing patch to not activate.");
        }
    }
}
