using System.Collections;
using GameNetcodeStuff;
using HarmonyLib;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHBushWolfEnemy
{
    // Stops the Kidnapper Fox from infinetly reeling you in with its toungue / Spawning a body when they kill you

    [HarmonyPatch(typeof(BushWolfEnemy), "KillAnimationOnPlayer", typeof(PlayerControllerB))]
    internal static class BushWolfEnemyKillAnimationOnPlayerPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(BushWolfEnemy __instance, PlayerControllerB player, ref IEnumerator __result)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("KIDNAPPER FOX - Overriding killAnimationOnPlayer() with a fixed version");
            __result = CFBushWolfEnemy.KillAnimationOnPlayerDeadBodyFixed(__instance, player, player.deadBody);

            return false;
        }
    }

    [HarmonyPatch(typeof(BushWolfEnemy), "CancelReelingPlayerIn")]
    internal static class BushWolfEnemyCancelReelingPlayerInPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(BushWolfEnemy __instance)
        {
            if (MainKillPlayerPatch.CutTongueAttack)
            {
                if (NoInstaKillsConfig.DebugLogs.Value)
                    Plugin.Log.LogDebug("KIDNAPPER FOX - Overriding CancelReelingPlayerIn() with a fixed version");
                CFBushWolfEnemy.CancelReelingPlayerInSFXful(__instance);

                return false;
            }

            return true;
        }
    }
}
