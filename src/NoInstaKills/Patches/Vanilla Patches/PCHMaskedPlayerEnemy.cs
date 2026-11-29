using System.Collections;
using HarmonyLib;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHMaskedPlayerEnemy
{
    //Maskeds infecting you to not spawn a new masked

    [HarmonyPatch(typeof(MaskedPlayerEnemy), "killAnimation")]
    internal static class MaskedPlayerEnemykillAnimationPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(MaskedPlayerEnemy __instance, ref IEnumerator __result)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("MASKED - Overriding killAnimation() with a fixed version");
            __result = CFMaskedPlayerEnemy.killAnimationMimicFixed(__instance);

            return false;
        }
    }

    [HarmonyPatch(typeof(MaskedPlayerEnemy), nameof(MaskedPlayerEnemy.killAnimation), MethodType.Enumerator)]
    internal static class MaskedPlayerEnemyKillAnimationPatch
    {

    }
}
