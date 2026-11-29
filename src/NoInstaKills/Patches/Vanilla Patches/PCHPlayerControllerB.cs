using GameNetcodeStuff;
using HarmonyLib;
using NoInstaKills.CustomData;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHPlayerControllerB
{
    [HarmonyPatch(typeof(PlayerControllerB), "Awake")]
    internal static class PlayerControllerBAwakePatch
    {
        [HarmonyPostfix]
        private static void Postfix(PlayerControllerB __instance)
        {
            if (__instance.gameObject.GetComponent<CDPlayerControllerB>() != null)
                return;
            __instance.gameObject.AddComponent<CDPlayerControllerB>();
            Plugin.Log.LogDebug("PLAYERCONTROLLERB - Adding CDPlayerControllerB to PlayerControllerB");
        }
    }
}
