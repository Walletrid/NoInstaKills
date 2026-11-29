using System;
using System.Collections;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFFlowermanAI
{

    public static float TemporaryMovementSpeed;

    public static IEnumerator killAnimationDeadBodyFixed(FlowermanAI bracken)
    {
        WalkieTalkie.TransmitOneShotAudio(bracken.crackNeckAudio, bracken.crackNeckSFX);
        bracken.crackNeckAudio.PlayOneShot(bracken.crackNeckSFX);
        Vector3 endPosition = bracken.playerRay.GetPoint(1f);
        if (endPosition.y < -80.0)
        {
            Vector3 startingPosition = bracken.transform.position;
            for (int i = 0; i < 5; ++i)
            {
                bracken.transform.position = Vector3.Lerp(startingPosition, endPosition, i / 5f);
                yield return null;
            }
            bracken.transform.position = endPosition;
            startingPosition = new Vector3();
        }
        bracken.creatureAnimator.SetBool("killing", false);
        bracken.creatureAnimator.SetBool("carryingBody", true);
        yield return new WaitForSeconds(0.65f);
        if (bracken.inSpecialAnimationWithPlayer != null)
        {
            bracken.inSpecialAnimationWithPlayer.KillPlayer(Vector3.zero, causeOfDeath: CauseOfDeath.Strangulation);
            bracken.inSpecialAnimationWithPlayer.snapToServerPosition = false;
            float startTime = Time.timeSinceLevelLoad;
            if (bracken.inSpecialAnimationWithPlayer.isPlayerDead)
            {
                yield return new WaitUntil((Func<bool>) (() => bracken.inSpecialAnimationWithPlayer.deadBody != null || Time.timeSinceLevelLoad - startTime > 2.0));
            }
            else
            {
                bracken.inSpecialAnimationWithPlayer.averageVelocity = 0.0f;
                bracken.inSpecialAnimationWithPlayer.velocityAverageCount = 0;
                CFEnemyAI.SetEnemyStunnedAudioless(bracken, true, 3);
            }
        }
        if (bracken.inSpecialAnimationWithPlayer == null || bracken.inSpecialAnimationWithPlayer.deadBody == null)
        {
            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug($"BRACKEN - inSpecialAnimationWithPlayer = {bracken.inSpecialAnimationWithPlayer}");
            bracken.inSpecialAnimationWithPlayer.movementSpeed = TemporaryMovementSpeed;
            bracken.inSpecialAnimationWithPlayer.movementSpeed = 0;

            if (NoInstaKillsConfig.DebugLogs.Value)
                Plugin.Log.LogDebug("BRACKEN - Flowerman: Player body was not spawned");
            bracken.FinishKillAnimation(false);
        }
        else
        {
            bracken.inSpecialAnimationWithPlayer.deadBody.bodyBleedingHeavily = true;
            bracken.FinishKillAnimation();
        }
    }
}
