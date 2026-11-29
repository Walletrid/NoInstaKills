using System.Collections;
using GameNetcodeStuff;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFBushWolfEnemy
{
    public static IEnumerator KillAnimationOnPlayerDeadBodyFixed(BushWolfEnemy fox, PlayerControllerB player, DeadBodyInfo body)
    {
        float time = Time.realtimeSinceStartup;
        if (player.isPlayerDead)
        {
            yield return new WaitUntil(() => Time.realtimeSinceStartup - time > 1f || player.deadBody != null);
            if (player.deadBody != null)
            {
                body = player.deadBody;
                body.matchPositionExactly = true;
                body.attachedTo = fox.playerBodyHeadPoint;
                body.attachedLimb = player.deadBody.bodyParts[0];
            }
            yield return new WaitForSeconds(0.25f);
            fox.DropBody();

            yield break;
        }

        MainKillPlayerPatch.CutTongueAttack = true;

        if (player.deadBody != null && !player.isPlayerDead)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug($"KIDNAPPER FOX - Destroyed player.deadBody ({player.deadBody})");
            Object.Destroy(player.deadBody);
        }

        fox.CancelReelingPlayerIn();
        fox.SwitchToBehaviourState(0);
    }

    public static void CancelReelingPlayerInSFXful(BushWolfEnemy fox)
    {
        if (fox.previousState != 2 && fox.previousState != 1 && fox.currentBehaviourStateIndex != 2)
            return;
        if (fox.dragging)
           fox.creatureVoice.Stop();
        //fox.growlAudio.Stop();
        fox.tongueAudio.Stop();
        fox.creatureVoice.PlayOneShot(fox.killSFX);
        WalkieTalkie.TransmitOneShotAudio(fox.growlAudio, fox.killSFX);
        fox.playedTongueAudio = false;
        fox.tongueTarget = null;
        fox.tongue.localScale = Vector3.one;
        fox.creatureAnimator.SetBool("ReelingPlayerIn", false);
        fox.creatureAnimator.SetBool("ShootTongue", false);
        fox.shootTongueTimer = 0.0f;
        fox.timeSinceAdjustingPosition = 0.0f;
        if (fox.draggingPlayer != null)
        {
            fox.draggingPlayer.inShockingMinigame = false;
            fox.draggingPlayer.inSpecialInteractAnimation = false;
            fox.draggingPlayer.shockingTarget = null;
            fox.draggingPlayer.disableInteract = false;
        }
        fox.draggingPlayer = null;
        fox.dragging = false;
        fox.startedShootingTongue = false;

        MainKillPlayerPatch.CutTongueAttack = false;
    }
}
