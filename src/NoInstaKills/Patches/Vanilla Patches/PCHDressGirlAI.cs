using HarmonyLib;
using NoInstaKills.CustomData;
using NoInstaKills.CustomFunctions;
using UnityEngine;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHDressGirlAI
{
    // Stopping Ghost Girls from damaging you multiple times

    [HarmonyPatch(typeof(DressGirlAI), "OnCollideWithPlayer", typeof(Collider))]
    internal static class DressGirlAIOnCollideWithPlayerPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(DressGirlAI __instance, Collider other)
        {
            CDDressGirlAI customData = __instance.GetTableCDDressGirlAI();

            if (!__instance.hauntingLocalPlayer)
                return false;
            if (customData.GirlHurtOnce)
            {
                if (__instance.currentBehaviourStateIndex == 1)
                {
                    if (NoInstaKillsConfig.DebugLogs.Value)
                        Plugin.Log.LogDebug("GHOST GIRL - Stopping a ghost girl from doing double, triple, or infinitiple damage");
                    __instance.StopChasing();
                }
                return false;
            }

            customData.GirlHurtOnce = true;
            return true;
        }
    }

    [HarmonyPatch(typeof(DressGirlAI), "BeginChasing")]
    internal static class DressGirlAIBeginChasingPatch
    {
        [HarmonyPrefix]
        private static void Prefix(DressGirlAI __instance)
        {
            CDDressGirlAI customData = __instance.GetTableCDDressGirlAI();

            if (__instance.currentBehaviourStateIndex != 1)
            {
                customData.GirlHurtOnce = false;
            }
        }
    }
}
