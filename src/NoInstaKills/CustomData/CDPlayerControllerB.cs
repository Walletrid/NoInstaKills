using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;

namespace NoInstaKills.CustomData;

public class CDPlayerControllerB : NetworkBehaviour
{
    public static bool cdPlayerScriptCached;

    public NetworkVariable<float> timeSinceKillPlayer = new (
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
        );

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        timeSinceKillPlayer.OnValueChanged += OnStatChanged;
    }

    public override void OnNetworkDespawn()
    {
        timeSinceKillPlayer.OnValueChanged -= OnStatChanged;
        base.OnNetworkDespawn();
    }

    private void OnStatChanged(float previousValue, float newValue)
    {
        newValue = Time.realtimeSinceStartup;
        Plugin.Log.LogDebug("PLAYERCONTROLLERB - Setting timeSinceKillPlayer to a new time");
    }

    public static bool GetTimeSinceKillPlayer(int playerId, float referenceTime)
    {
        PlayerControllerB playerScript = StartOfRound.Instance.allPlayerScripts[playerId];
        CDPlayerControllerB? cdPlayerScript = null;
        if (!cdPlayerScriptCached)
        {
            cdPlayerScript = playerScript.gameObject.GetComponent<CDPlayerControllerB>();
            cdPlayerScriptCached = true;
        }

        if (cdPlayerScript == null)
            return false;

        if (Time.realtimeSinceStartup - cdPlayerScript.timeSinceKillPlayer.Value < referenceTime)
        {
            return true;
        }

        return false;
    }
}
