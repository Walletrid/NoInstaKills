using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFVehicleController
{
    public static void DestroyCarKillPlayerless(VehicleController vehicle)
    {
        if (vehicle.carDestroyed)
            return;
        vehicle.carDestroyed = true;
        vehicle.magnetedToShip = false;
        StartOfRound.Instance.isObjectAttachedToMagnet = false;
        vehicle.CollectItemsInTruck();
        vehicle.underExtremeStress = false;
        if (NoInstaKillsConfig.DebugLogs.Value)
            Plugin.Log.LogDebug("CRUISER OR OTHER VEHICLES - Destroy truck");
        vehicle.keyObject.enabled = false;
        vehicle.engineAudio1.Stop();
        vehicle.engineAudio2.Stop();
        vehicle.turbulenceAudio.Stop();
        vehicle.rollingAudio.Stop();
        vehicle.radioAudio.Stop();
        vehicle.extremeStressAudio.Stop();
        vehicle.honkingHorn = false;
        vehicle.hornAudio.Stop();
        vehicle.tireSparks.Stop();
        vehicle.skiddingAudio.Stop();
        vehicle.turboBoostAudio.Stop();
        vehicle.turboBoostParticle.Stop();
        RoundManager.Instance.PlayAudibleNoise(vehicle.engineAudio1.transform.position, 20f, 0.8f, noiseID: 2692);
        vehicle.FrontLeftWheel.motorTorque = 0.0f;
        vehicle.FrontRightWheel.motorTorque = 0.0f;
        vehicle.FrontRightWheel.brakeTorque = 0.0f;
        vehicle.FrontLeftWheel.brakeTorque = 0.0f;
        for (int index = 0; index < vehicle.otherWheels.Length; ++index)
        {
            vehicle.otherWheels[index].motorTorque = 0.0f;
            vehicle.otherWheels[index].brakeTorque = 0.0f;
        }
        vehicle.leftWheelMesh.enabled = false;
        vehicle.rightWheelMesh.enabled = false;
        vehicle.backLeftWheelMesh.enabled = false;
        vehicle.backRightWheelMesh.enabled = false;
        vehicle.carHoodAnimator.gameObject.GetComponentInChildren<MeshRenderer>().enabled = false;
        vehicle.backDoorContainer.SetActive(false);
        vehicle.headlightsContainer.SetActive(false);
        vehicle.BreakWindshield();
        vehicle.destroyedTruckMesh.SetActive(true);
        vehicle.mainBodyMesh.gameObject.SetActive(false);
        foreach (Collider componentsInChild in vehicle.gameObject.GetComponentsInChildren<WheelCollider>())
            componentsInChild.enabled = false;
        vehicle.mainRigidbody.ResetCenterOfMass(); vehicle.mainRigidbody.AddForceAtPosition(Vector3.up * 1560f, vehicle.hoodFireAudio.transform.position - Vector3.up, ForceMode.Impulse);
        //Removed KillPlayer() thingy from right here
        if (vehicle.localPlayerInControl || vehicle.localPlayerInPassengerSeat)
        {
            if (GameNetworkManager.Instance.localPlayerController.health <= NoInstaKillsConfig.InstaKillDamage.Value)
            {
                if (NoInstaKillsConfig.DebugLogs.Value)
                    Plugin.Log.LogDebug($"CRUISER OR OTHER VEHICLES - Killing player with force magnitude of : {(Vector3.up * 27f + 20f * Random.insideUnitSphere).magnitude}");
                MainKillPlayerPatch.ForceDeath = true;
                GameNetworkManager.Instance.localPlayerController.KillPlayer(Vector3.up * 27f + 20f * Random.insideUnitSphere, causeOfDeath: CauseOfDeath.Blast, deathAnimation: 6, positionOffset: Vector3.up * 1.5f);
            }
            GameNetworkManager.Instance.localPlayerController.playerBodyAnimator.ResetTrigger(NoInstaKillsConfig.stopAnimationID);
        }
        InteractTrigger[] componentsInChildren = vehicle.gameObject.GetComponentsInChildren<InteractTrigger>();
        for (int index2 = 0; index2 < componentsInChildren.Length; ++index2)
        {
            componentsInChildren[index2].interactable = false;
            componentsInChildren[index2].CancelAnimationExternally();
        }
        CFLandmine.SpawnExplosionExtraFeatures(vehicle.transform.position + vehicle.transform.forward + Vector3.up * 1.5f, true, 6f, 10f, 30, 200f, vehicle.truckDestroyedExplosion, true, deathAnimation: 6);
    }
}
