using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace NoInstaKills;

[BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("tech.rethunk.mortar.ConfigSync")]
[BepInPlugin(MyPluginInfo.Id, MyPluginInfo.Name, MyPluginInfo.Version)]
[BepInProcess("Lethal Company.exe")]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;

    public static AssetBundle SFXAssetBundle { get; private set; }

    public static AudioClip MaskBreakingSFX;

    // Settings here are each player's own. Use ConfigSync for ones the whole lobby should share.

    private void Awake()
    {
        Log = Logger;

        // ------------------------------------------------------ Asset Bundle Loading ------------------------------------------------------------------------------
        // Loading the asset bundle with the Mask Breaking SFX (Here because I can just use Info.Location)
        string pluginFolder = Path.GetDirectoryName(Info.Location);

        // Getting the bundle
        string bundlePath = Path.Combine(pluginFolder, "noinstakills-sfx");

        // Loading the bundle
        SFXAssetBundle = AssetBundle.LoadFromFile(bundlePath);

        if (SFXAssetBundle == null)
        {
            Log.LogError($"Failed to load AssetBundle from {bundlePath}!");
        }
        else
        {
            MaskBreakingSFX = SFXAssetBundle.LoadAsset<AudioClip>("MaskBreakingSFX");
        }
        // ------------------------------------------------------ Asset Bundle Loading ------------------------------------------------------------------------------

        // Starting up the config
        new NoInstaKillsConfig(this, Config);

        var harm = new Harmony(MyPluginInfo.Id);
        harm.PatchAll();

        Log.LogInfo($"{MyPluginInfo.Name} {MyPluginInfo.Version} loaded");
    }
}
