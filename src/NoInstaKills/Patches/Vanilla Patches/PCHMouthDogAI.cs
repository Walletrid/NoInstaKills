using System.Collections;
using HarmonyLib;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHMouthDogAI
{
    [HarmonyPatch(typeof(MouthDogAI), nameof(MouthDogAI.KillPlayer), new[] { typeof(int) })]
    internal static class MouthDogAIKillPlayerPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ref IEnumerator __result, MouthDogAI __instance, int playerId)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("EYELESS DOG - Overriding killPlayer() with a fixed version");
            __result = CFMouthDogAI.KillPlayerDeadBodyFixed(__instance, playerId);

            return false;
        }
    }
}
