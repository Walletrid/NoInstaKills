using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using ConfigSync;
using HarmonyLib;
using UnityEngine;

namespace NoInstaKills;

class NoInstaKillsConfig
{
    //Random place for this
    public static readonly int stopAnimationID = Animator.StringToHash("SA_stopAnimation");


    internal static SyncedEntry<int> InstaKillDamage { get; private set; } = null!;
    //Causes of death
    internal static SyncedEntry<bool> BlastDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> CrushDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> DrownDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> FanDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> MaulingDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> SnippingDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> KickingDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> StrangulationDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> UnknownDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> ElectrocutionDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> GravityDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> InertiaDamageYesDeath { get; private set; } = null!;
    //Modded enemies causes of death
    internal static SyncedEntry<bool> SuffocationDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> BurningDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> StabbingDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> GunshotsDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> BludgeoningDamageYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> ScratchingDamageYesDeath { get; private set; } = null!;
    //Death Animations
    internal static SyncedEntry<bool> NoBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> DefaultBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> GenericDecapitatedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> SpringHeadBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> CharredBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> ComedyMaskedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> TragedyMaskedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> PulverizedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> BisectedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> FoxDecapitatedBodyYesDeath { get; private set; } = null!;
    internal static SyncedEntry<bool> DissolvedBodyYesDeath { get; private set; } = null!;
    //Debug logs
    internal static ConfigEntry<bool> DebugLogs { get; private set; } = null!;

    public NoInstaKillsConfig(Plugin plugin,ConfigFile cfg)
    {
        //Temporarily disables auto-saving of the config since it's inefficient
        cfg.SaveOnConfigSet = false;

        //Registering configs ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        SyncedConfig shared = SyncedConfig.For(plugin);
        InstaKillDamage = shared.Share(cfg.Bind("General", "Insta-Kill damage", 100, "Defines how much damage a insta-Kill attack should do (RECOMMENDED TO KEEP AT 100, MAKING IT FAIR AND BALANCED)"));
        // Causes of Death ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        BlastDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Blast Damage", false, "Defines if taking damage to a source that has cause of death as BLAST, is able to insta-kill you. (Example: Landmine explosion)"));
        CrushDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Crush Damage", false, "Defines if taking damage to a source that has cause of death as CRUSHING, is able to insta-kill you. (Example: Spike trap)"));
        DrownDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Drown Damage", false, "Defines if taking damage to a source that has cause of death as DROWNING, is able to insta-kill you. (Example: Drowning in water)"));
        FanDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Fan Damage", false, "Defines if taking damage to a source that has cause of death as FAN, is able to insta-kill you. (Example: Facility interior's main entrance fan)"));
        MaulingDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Mauling Damage", false, "Defines if taking damage to a source that has cause of death as MAULING, is able to insta-kill you. (Example: Eyeless dog)"));
        SnippingDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Snipping Damage", false, "Defines if taking damage to a source that has cause of death as SNIPPING, is able to insta-kill you. (Example: Clay Surgeon / Barber)"));
        KickingDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Kicking Damage", false, "Defines if taking damage to a source that has cause of death as KICKING, is able to insta-kill you. (Example: Nutcracker if you walk too close)"));
        StrangulationDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Strangulation Damage", false, "Defines if taking damage to a source that has cause of death as STRANGULATION, is able to insta-kill you. (Example: Coil-head)"));
        UnknownDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Unknown Damage", false, "Defines if taking damage to a source that has cause of death as UNKNOWN, is able to insta-kill you. (Example: Ghost Girl)"));
        ElectrocutionDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Electrocution Damage", false, "Defines if taking damage to a source that has cause of death as ELECTROCUTION, is able to insta-kill you. (Example: Lightning))"));
        GravityDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Gravity Damage", false, "Defines if taking damage to a source that has cause of death as GRAVITY, is able to insta-kill you. (Example: Hitting something with the jetpack at high speeds))"));
        InertiaDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Inertia Damage", false, "Defines if taking damage to a source that has cause of death as INERTIA, is able to insta-kill you. (Example: Crashing going too fast with a Cruiser))"));
        // Modded insta-kill Causes of Death
        SuffocationDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Suffocation Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as SUFFOCATION, is able to insta-kill you. (Not insta-kill, but example: Snare Flea)"));
        BurningDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Burning Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as BURNING, is able to insta-kill you. (Not insta-kill, but example: Old Bird's torch))"));
        StabbingDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Stabbing Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as STABBING, is able to insta-kill you. (Not insta-kill, but example: Butler))"));
        GunshotsDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Gunshots Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as GUNSHOTS, is able to insta-kill you. (Example: Nutcracker's shotgun))"));
        BludgeoningDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Bludgeoning Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as BLUDGEONING, is able to insta-kill you. (Not insta-kill, but example: Shovel attack))"));
        ScratchingDamageYesDeath = shared.Share(cfg.Bind("Causes of Death", "Scratching Damage (Modded causes)", false, "Defines if taking damage to a source that has cause of death as SCRATCHING, is able to insta-kill you. (Not insta-kill, but example: Feiopar)))"));
        //Death Animations --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        DefaultBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Default body", false, "Defines if taking damage from a source where death would result in a normal body, is able to insta-kill you. (Example: Most damage sources, such as Eyeless dogs, Jesters, etc.)"));
        GenericDecapitatedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Generic Decapitated body", false, "Defines if taking damage from a source where death would result in a decapitated body, is able to insta-kill you. (Example: Ghost Girl)"));
        SpringHeadBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Spring-head body", false, "Defines if taking damage from a source where death would result in a body with a spring instead of a head, is able to insta-kill you. (Not insta-kill, but example: Coil-head)"));
        CharredBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Charred body", false, "Defines if taking damage from a source where death would result in a charred/electrocuted body, is able to insta-kill you. (Example: Lighting)"));
        ComedyMaskedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Comedy-masked body", false, "Defines if taking damage from a source where death would result in a body using a comedy mask, is able to insta-kill you. (Example: Putting on a comedy mask)"));
        TragedyMaskedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Tragedy-masked body", false, "Defines if taking damage from a source where death would result in a body using a tragedy mask, is able to insta-kill you. (Example: Putting on a tragedy mask)"));
        PulverizedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Pulverized body", false, "Defines if taking damage from a source where death would result in a burnt body, is able to insta-kill you. (Example: Cruiser explosion)"));
        BisectedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Bisected body", false, "Defines if taking damage from a source where death would result in a split in half body, is able to insta-kill you. (Example: Clay Surgeon / Barber)"));
        FoxDecapitatedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Fox Decapitated body", false, "Defines if taking damage from a source where death would result in a decapitated body (Kidnapper Fox variant), is able to insta-kill you.)"));
        DissolvedBodyYesDeath = shared.Share(cfg.Bind("Death Animations", "Bisected body", false, "Defines if taking damage from a source where death would result in a body without hands nor feet, is able to insta-kill you. (Not insta-kill, but example: Hygrodere)"));
        //Debug logs --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        DebugLogs = cfg.Bind("Developer", "Debug Logs", false, "Enables or disables this mod's debug logs. They sometimes spam a lot of information, so it's not recommended to enable this if you're not debugging anything.");
        //Configs registered ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //Removes old Configs
        ClearOrphanedEntries(cfg);

        //Manually saves
        cfg.Save();

        //Re-enables so changes are auto-applied
        cfg.SaveOnConfigSet = true;

    static void ClearOrphanedEntries(ConfigFile cfg)
    {
        // Find the private property `OrphanedEntries` from the type `ConfigFile` //
        PropertyInfo orphanedEntriesProp = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries");
        // And get the value of that property from our ConfigFile instance //
        var orphanedEntries = (Dictionary<ConfigDefinition, string>)orphanedEntriesProp.GetValue(cfg);
        // And finally, clear the `OrphanedEntries` dictionary //
        orphanedEntries.Clear();
    }
    }
}
