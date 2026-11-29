using HarmonyLib;
using NoInstaKills.CustomFunctions;

namespace NoInstaKills.Patches.Vanilla_Patches;

public class PCHVehicleController
{
    // Stops the Cruiser from force-killing you if you're in any of the seats (Dealing double damage [KillPlayer() + Landmine.SpawnExplosion])
    [HarmonyPatch(typeof(VehicleController), "DestroyCar")]
    internal static class VehicleControllerDestroyCarPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(VehicleController __instance)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("CRUISER OR OTHER VEHICLES - Overriding DestroyCar() with a fixed version");
            CFVehicleController.DestroyCarKillPlayerless(__instance);

            return false;
        }
    }
}
