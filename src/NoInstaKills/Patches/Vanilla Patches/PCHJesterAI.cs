using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using NoInstaKills.CustomData;
using NoInstaKills.CustomFunctions;
using UnityEngine;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHJesterAI
{
    private static CDJesterAI? customData;

    // Stops jesters from getting stuck for 2 seconds if it doesn't kill you

    [HarmonyPatch(typeof(JesterAI), nameof(JesterAI.Start))]
    internal static class JesterAIAwakePatch
    {
        [HarmonyPrefix]
        private static void Prefix(JesterAI __instance)
        {
            __instance.GetTableCDJesterAI();
        }
    }

    [HarmonyPatch(typeof(JesterAI), nameof(JesterAI.killPlayerAnimation), typeof(int))]
    internal static class JesterAIkillPlayerAnimationPatch
    {
        [HarmonyPrefix]
        private static void Prefix(JesterAI __instance, int playerId)
        {
            customData = __instance.GetTableCDJesterAI();

            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("JESTER - Caching playerId");
            customData.CachedPlayerId = playerId;
        }
    }


    [HarmonyPatch(typeof(JesterAI), nameof(JesterAI.killPlayerAnimation), MethodType.Enumerator)]
    internal static class JesterAIkillPlayerAnimationTranspiler
    {
        public static WaitUntil CustomWaitUntil(Func<bool> orig)
        {
            Plugin.Log.LogDebug("JESTER - Intercepted WaitUntil(). Now overriding it...");
            return new WaitUntil(() =>
            {
                if (orig() || CDPlayerControllerB.GetTimeSinceKillPlayer(customData!.CachedPlayerId, 2))
                {
                    CDPlayerControllerB.cdPlayerScriptCached = false;
                    return true;
                }
                return false;
            });

        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            Plugin.Log.LogDebug("JESTER - Running killPlayerAnimation() transpiler");

            var matcher = new CodeMatcher(instructions);

            matcher.MatchForward(false,
                new CodeMatch(i => i.opcode == OpCodes.Newobj && (i.operand?.ToString()?.Contains(".ctor(System.Func`1[System.Boolean])") ?? false)),
                             new CodeMatch(i => i.opcode == OpCodes.Stfld && (i.operand?.ToString()?.Contains("<>2__current") ?? false)));

            if (matcher.IsValid)
            {
                Plugin.Log.LogDebug("JESTER - Found 'yield return WaitUntil()'. Patching it out with a fixed version...");

                //In "WaitUntil::.ctor"

                matcher.SetInstruction(CodeInstruction.Call(typeof(JesterAIkillPlayerAnimationTranspiler), nameof(CustomWaitUntil)));
            }

            return matcher.InstructionEnumeration();
        }
    }
}
