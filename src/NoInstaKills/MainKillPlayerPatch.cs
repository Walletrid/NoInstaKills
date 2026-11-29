using GameNetcodeStuff;
using HarmonyLib;
using NoInstaKills.CustomData;
using UnityEngine;

namespace NoInstaKills;

public class MainKillPlayerPatch
{
    public static bool ForceDeath;

    public static bool CutTongueAttack;

    private static void CleanUpLeftovers()
    {
        ForceDeath = false; // Unforces instakills
        StartOfRound.Instance.playedDrowningSFX = false; // Disables the drowning SFX so it can play again later
    }

    [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer", typeof(Vector3), typeof(bool), typeof(CauseOfDeath), typeof(int), typeof(Vector3), typeof(bool))]
    internal static class PlayerControllerBKillPlayerPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(PlayerControllerB __instance, Vector3 bodyVelocity, bool spawnBody, CauseOfDeath causeOfDeath, int deathAnimation, Vector3 positionOffset, bool setOverrideDropItems)
        {
            // Checks if the player should be forced to die
            if (ForceDeath ||
                (!spawnBody && NoInstaKillsConfig.NoBodyYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Blast && NoInstaKillsConfig.BlastDamageYesDeath.Value) || // Causes of Death ---
                (causeOfDeath == CauseOfDeath.Crushing && NoInstaKillsConfig.CrushDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Drowning && NoInstaKillsConfig.DrownDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Fan && NoInstaKillsConfig.FanDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Mauling && NoInstaKillsConfig.MaulingDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Snipping && NoInstaKillsConfig.SnippingDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Kicking && NoInstaKillsConfig.KickingDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Strangulation && NoInstaKillsConfig.StrangulationDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Unknown && NoInstaKillsConfig.UnknownDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Electrocution && NoInstaKillsConfig.ElectrocutionDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Gravity && NoInstaKillsConfig.GravityDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Inertia && NoInstaKillsConfig.InertiaDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Suffocation && NoInstaKillsConfig.SuffocationDamageYesDeath.Value) || // Modded Causes of Death
                (causeOfDeath == CauseOfDeath.Burning && NoInstaKillsConfig.BurningDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Stabbing && NoInstaKillsConfig.StabbingDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Gunshots && NoInstaKillsConfig.GunshotsDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Bludgeoning && NoInstaKillsConfig.BludgeoningDamageYesDeath.Value) ||
                (causeOfDeath == CauseOfDeath.Scratching && NoInstaKillsConfig.ScratchingDamageYesDeath.Value) ||
                (deathAnimation == 0 && NoInstaKillsConfig.DefaultBodyYesDeath.Value) || // Death Animations ---
                (deathAnimation == 1 && NoInstaKillsConfig.GenericDecapitatedBodyYesDeath.Value) ||
                (deathAnimation == 2 && NoInstaKillsConfig.SpringHeadBodyYesDeath.Value) ||
                (deathAnimation == 3 && NoInstaKillsConfig.CharredBodyYesDeath.Value) ||
                (deathAnimation == 4 && NoInstaKillsConfig.ComedyMaskedBodyYesDeath.Value) ||
                (deathAnimation == 5 && NoInstaKillsConfig.TragedyMaskedBodyYesDeath.Value) ||
                (deathAnimation == 6 && NoInstaKillsConfig.PulverizedBodyYesDeath.Value) ||
                (deathAnimation == 7 && NoInstaKillsConfig.BisectedBodyYesDeath.Value) ||
                (deathAnimation == 8 && NoInstaKillsConfig.FoxDecapitatedBodyYesDeath.Value) ||
                (deathAnimation == 9 && NoInstaKillsConfig.DissolvedBodyYesDeath.Value)
                )
            {
                CleanUpLeftovers();
                return true; //Force kills the player
            }

            CleanUpLeftovers();
            __instance.gameObject.GetComponent<CDPlayerControllerB>().timeSinceKillPlayer.Value = Time.realtimeSinceStartup; //Setting the timeSinceKillPlayer to right now :>

            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug($"KILL PLAYER - Checking if the player survives {NoInstaKillsConfig.InstaKillDamage.Value} damage...");
            if (__instance.health - NoInstaKillsConfig.InstaKillDamage.Value  > 0)
            {
                __instance.DamagePlayer(NoInstaKillsConfig.InstaKillDamage.Value, true, true, causeOfDeath, deathAnimation, false, bodyVelocity);
                if (NoInstaKillsConfig.DebugLogs.Value)
                    Plugin.Log.LogDebug($"KILL PLAYER - Player had {__instance.health + NoInstaKillsConfig.InstaKillDamage.Value} health (More than the Insta-Kill damage value set in the config [{NoInstaKillsConfig.InstaKillDamage.Value}]), so they will survive with {__instance.health}");

                return false;
            }

            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug($"KILL PLAYER - Player has less than {NoInstaKillsConfig.InstaKillDamage.Value} health, so they will not survive the attack. Resuming KillPlayer() function...");
            return true;
        }
    }
}
