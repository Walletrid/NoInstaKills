using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using NoInstaKills.CustomFunctions;
using UnityEngine;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHSpikeRoofTrap
{
    // Stopping Spike traps from damaging you multiple times
    [HarmonyPatch(typeof(SpikeRoofTrap), "Start")]
    internal static class SpikeRoofTrapStartPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SpikeRoofTrap __instance)
        {
            __instance.GetTableCDSpikeRoofTrap(); // Thanks Rider for the cool and easier way
        }
    }

    [HarmonyPatch(typeof(SpikeRoofTrap), "SlamSpikeTrapSequence")]
    internal static class SpikeRoofTrapSlamSpikeTrapSequencePatch
    {
        [HarmonyPostfix]
        private static void Postfix(SpikeRoofTrap __instance, ref IEnumerator __result)
        {
            __result = WrapCoroutine(__instance, __result);
        }

        private static IEnumerator WrapCoroutine(SpikeRoofTrap spikeTrap, IEnumerator orig)
        {
            while (orig.MoveNext())
            {
                yield return orig.Current;
            }

            // Runs when SlamSpikeTrapSequence actually finishes
            spikeTrap.GetTableCDSpikeRoofTrap().CrushedOnce = false;
        }
    }

    [HarmonyPatch(typeof(SpikeRoofTrap), "OnTriggerStay", typeof(Collider))]
    internal static class SpikeRoofTrapOnTriggerStayPatch
    {
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("SPIKE TRAP - Running OnTriggerStay() transpiler");

            var isCrushedOnce = SymbolExtensions.GetMethodInfo(() => IsCrushedOnce(null!));
            var setCrushedOnce = SymbolExtensions.GetMethodInfo(() => SetCrushedOnce(null!));

            var matcher = new CodeMatcher(instructions);

            // Finds the "isPlayerDead" check
            matcher.MatchForward(true,
                new CodeMatch(i => i.opcode == OpCodes.Ldfld && (i.operand?.ToString()?.Contains("isPlayerDead") ?? false)),
                             new CodeMatch(i => i.opcode == OpCodes.Brtrue))
                   .ThrowIfInvalid("SPIKE TRAP - Failed to find isPlayerDead check");;

            if (matcher.IsValid && NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("SPIKE TRAP - Found isPlayerDead check");

            var elsebranch = matcher.Instruction;

            // Adds the extra !customData.crushedOnce check
            matcher.Advance(1)
                .Insert(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, isCrushedOnce),
                    new CodeInstruction(elsebranch.opcode, elsebranch.operand));


            // Finds KillPlayer() and adds the extra code
            matcher.MatchForward(false, new CodeMatch(i => i.opcode == OpCodes.Callvirt && (i.operand?.ToString()?.Contains("KillPlayer(") ?? false)))
                .ThrowIfInvalid("SPIKE TRAP - Failed to find KillPlayer()")
                .Advance(1)
                .Insert(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, setCrushedOnce));

            if (matcher.IsValid && NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("SPIKE TRAP - Found KillPlayer() and added the extra code");

            return matcher.InstructionEnumeration();
        }

        private static void SetCrushedOnce(SpikeRoofTrap spikeTrap)
        {
            spikeTrap!.GetTableCDSpikeRoofTrap().CrushedOnce = true;
        }

        private static bool IsCrushedOnce(SpikeRoofTrap spikeTrap)
        {
            return spikeTrap!.GetTableCDSpikeRoofTrap().CrushedOnce;
        }
    }
}
