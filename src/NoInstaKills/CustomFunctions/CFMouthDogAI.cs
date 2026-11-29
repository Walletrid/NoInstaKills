using System.Collections;
using GameNetcodeStuff;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFMouthDogAI : MouthDogAI
{
    public static IEnumerator KillPlayerDeadBodyFixed(MouthDogAI eyelessDog, int playerId)
    {
        if (eyelessDog.IsOwner)
        {
            eyelessDog.agent.speed = Mathf.Clamp(eyelessDog.agent.speed, 2f, 0f);
        }
        Debug.Log("killing player A");
        eyelessDog.creatureVoice.pitch = Random.Range(0.96f, 1.04f);
        eyelessDog.creatureVoice.PlayOneShot(eyelessDog.killPlayerSFX, 1f);
        PlayerControllerB killPlayer = StartOfRound.Instance.allPlayerScripts[playerId];
        eyelessDog.inKillAnimation = true;
        if (!eyelessDog.isEnemyDead)
        {
            eyelessDog.creatureAnimator.SetTrigger("EndLungeKill");
        }
        Debug.Log("killing player B");
        if (GameNetworkManager.Instance.localPlayerController == killPlayer)
        {
            killPlayer.KillPlayer(Vector3.zero, spawnBody: true, CauseOfDeath.Mauling);
            if (killPlayer.isPlayerDead)
            {
                killPlayer.enemyWaitingForBodyRagdoll = eyelessDog;
            }
        }
        float startTime = Time.timeSinceLevelLoad;
        if (killPlayer.isPlayerDead)
        {
            yield return new WaitUntil(() => killPlayer.deadBody != null || Time.timeSinceLevelLoad - startTime > 2f);
        }
        if (killPlayer.deadBody == null)
        {
            Debug.Log("Giant dog: Player body was not spawned or found within 2 seconds.");
            killPlayer.inAnimationWithEnemy = null;
            eyelessDog.inKillAnimation = false;
            eyelessDog.TakeBodyInMouth(killPlayer.deadBody);
            startTime = Time.timeSinceLevelLoad;
            Quaternion rotateTo = Quaternion.Euler(new Vector3(0f, RoundManager.Instance.YRotationThatFacesTheFarthestFromPosition(eyelessDog.transform.position + Vector3.up * 0.6f), 0f));
            Quaternion rotateFrom = eyelessDog.transform.rotation;
            while (Time.timeSinceLevelLoad - startTime < 2f)
            {
                yield return null;
                if (eyelessDog.IsOwner)
                {
                    eyelessDog.transform.rotation = Quaternion.RotateTowards(rotateFrom, rotateTo, 60f * Time.deltaTime);
                }
            }
            yield return new WaitForSeconds(3.01f);
            eyelessDog.DropCarriedBody();
        }
        else
        {
            eyelessDog.TakeBodyInMouth(killPlayer.deadBody);
            startTime = Time.timeSinceLevelLoad;
            Quaternion rotateTo = Quaternion.Euler(new Vector3(0f, RoundManager.Instance.YRotationThatFacesTheFarthestFromPosition(eyelessDog.transform.position + Vector3.up * 0.6f), 0f));
            Quaternion rotateFrom = eyelessDog.transform.rotation;
            while (Time.timeSinceLevelLoad - startTime < 2f)
            {
                yield return null;
                if (eyelessDog.IsOwner)
                {
                    eyelessDog.transform.rotation = Quaternion.RotateTowards(rotateFrom, rotateTo, 60f * Time.deltaTime);
                }
            }
            yield return new WaitForSeconds(3.01f);
            eyelessDog.DropCarriedBody();
        }
        eyelessDog.suspicionLevel = 2;
        eyelessDog.SwitchToBehaviourStateOnLocalClient(2);
        eyelessDog.endingLunge = true;
        eyelessDog.inKillAnimation = false;
    }
}
