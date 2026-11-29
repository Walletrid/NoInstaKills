using System.Collections;
using HarmonyLib;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHFlowermanAI
{
    // Stops the Bracken from spawning a random body when it damages you

    [HarmonyPatch(typeof(FlowermanAI), "killAnimation")]
    internal static class FlowermanAIkillAnimationPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(FlowermanAI __instance, ref IEnumerator __result)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("BRACKEN - Overriding killAnimation() with a fixed version");
            __result = CFFlowermanAI.killAnimationDeadBodyFixed(__instance);

            return false;
        }
    }

    [HarmonyPatch(typeof(FlowermanAI), "FinishKillAnimation", typeof(bool))]
    internal static class FlowermanAIFinishKillAnimationPatch
    {
        private static void Prefix(FlowermanAI __instance, bool carryingBody)
        {
            __instance.inSpecialAnimationWithPlayer.movementSpeed = CFFlowermanAI.TemporaryMovementSpeed;
            CFFlowermanAI.TemporaryMovementSpeed = 0;
        }
    }
}
