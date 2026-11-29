using HarmonyLib;
using UnityEngine;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHHauntedMaskItem
{
    //HauntedMaskItems to not spawn new maskeds

    [HarmonyPatch(typeof(HauntedMaskItem), "FinishAttaching")]
    internal static class HauntedMaskItemFinishAttachingPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(HauntedMaskItem __instance)
        {
            if (__instance.IsOwner && !__instance.finishedAttaching)
            {
                //Runs the Damage check in here because I'm too stupid to think of a better way to check if the player survives and if I did not do this. I'd literally have to rewrite Vanilla code (I'm kind of already doing it in this code), which would be useless. And like, if I check it right now. If it doesn't succeed, it ain't running again up there :>
                if (__instance.previousPlayerHeldBy.health - NoInstaKillsConfig.InstaKillDamage.Value  > 0 &&
                    ((__instance.maskTypeId == 5 && !NoInstaKillsConfig.TragedyMaskedBodyYesDeath.Value) ||
                     (__instance.maskTypeId == 4 && !NoInstaKillsConfig.ComedyMaskedBodyYesDeath.Value) ||
                     (__instance.maskTypeId != 4 && __instance.maskTypeId != 5)))
                {
                    if (NoInstaKillsConfig.DebugLogs.Value)
                        Plugin.Log.LogDebug($"Player had {__instance.previousPlayerHeldBy.health} health (More than the Insta-Kill damage value set in the config [{NoInstaKillsConfig.InstaKillDamage.Value}]), so they will survive with {__instance.previousPlayerHeldBy.health - NoInstaKillsConfig.InstaKillDamage.Value}");
                    __instance.previousPlayerHeldBy.DamagePlayer(NoInstaKillsConfig.InstaKillDamage.Value, true, true, CauseOfDeath.Suffocation, deathAnimation: __instance.maskTypeId, false, Vector3.zero);
                    HUDManager.Instance.UIAudio.PlayOneShot(Plugin.MaskBreakingSFX, 1f);
                    __instance.CancelAttachToPlayerOnLocalClient();
                    return false;
                }
            }

            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("HAUNTED MASK - Resuming the FinishAttaching() function since either the player wont survive or this isn't the player using the mask,...");
            return true;
        }
    }
}
