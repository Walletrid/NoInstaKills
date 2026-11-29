using HarmonyLib;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHCaveDwellerAI
{
    //Maneaters to be able to kill you on second attack

    [HarmonyPatch(typeof(CaveDwellerAI), "FinishKillAnimation")]
    internal static class CaveDwellerAIFinishKillAnimationPatch
    {
        [HarmonyPostfix]
        private static void Postfix(CaveDwellerAI __instance)
        {
            __instance.startingKillAnimationLocalClient = false; // This variable stops the Maneater from killing you
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("MANEATER - Fixed Maneater from not killing the player");
        }
    }
}
