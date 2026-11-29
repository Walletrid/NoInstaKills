using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFMaskedPlayerEnemy
{
    public static IEnumerator killAnimationMimicFixed(MaskedPlayerEnemy masked)
  {
    WalkieTalkie.TransmitOneShotAudio(masked.creatureSFX, masked.enemyType.audioClips[0]);
    masked.creatureSFX.PlayOneShot(masked.enemyType.audioClips[0]);
    Vector3 endPosition = masked.playerRay.GetPoint(0.7f);
    if (masked.isOutside && endPosition.y < -80.0)
      masked.SetEnemyOutside();
    else if (!masked.isOutside && endPosition.y > -80.0)
      masked.SetEnemyOutside(true);
    masked.inSpecialAnimationWithPlayer.disableSyncInAnimation = true;
    masked.inSpecialAnimationWithPlayer.disableLookInput = true;
    RoundManager.Instance.tempTransform.position = masked.inSpecialAnimationWithPlayer.transform.position;
    RoundManager.Instance.tempTransform.LookAt(endPosition);
    Quaternion startingPlayerRot = masked.inSpecialAnimationWithPlayer.transform.rotation;
    Quaternion targetRot = RoundManager.Instance.tempTransform.rotation;
    Vector3 startingPosition = masked.transform.position;
    for (int i = 0; i < 8; ++i)
    {
      if (i > 0)
      {
        masked.transform.LookAt(masked.inSpecialAnimationWithPlayer.transform.position);
        masked.transform.eulerAngles = new Vector3(0.0f, masked.transform.eulerAngles.y, 0.0f);
      }
      masked.transform.position = Vector3.Lerp(startingPosition, endPosition, i / 8f);
      masked.inSpecialAnimationWithPlayer.transform.rotation = Quaternion.Lerp(startingPlayerRot, targetRot, i / 8f);
      masked.inSpecialAnimationWithPlayer.transform.eulerAngles = new Vector3(0.0f, masked.inSpecialAnimationWithPlayer.transform.eulerAngles.y, 0.0f);
      yield return null;
    }
    masked.transform.position = endPosition;
    masked.inSpecialAnimationWithPlayer.transform.rotation = targetRot;
    masked.inSpecialAnimationWithPlayer.transform.eulerAngles = new Vector3(0.0f, masked.inSpecialAnimationWithPlayer.transform.eulerAngles.y, 0.0f);
    yield return new WaitForSeconds(0.3f);
    masked.SetMaskGlow(true);
    yield return new WaitForSeconds(1.2f);
    masked.maskFloodParticle.Play();
    masked.creatureSFX.PlayOneShot(masked.enemyType.audioClips[2]);
    WalkieTalkie.TransmitOneShotAudio(masked.creatureSFX, masked.enemyType.audioClips[2]);
    yield return new WaitForSeconds(1.5f);
    masked.lastPlayerKilled = masked.inSpecialAnimationWithPlayer;
    if (masked.inSpecialAnimationWithPlayer != null)
    {
      bool inFactory = masked.inSpecialAnimationWithPlayer.transform.position.y < -80.0;
      masked.inSpecialAnimationWithPlayer.KillPlayer(Vector3.zero, false, CauseOfDeath.Strangulation, 4);
      masked.inSpecialAnimationWithPlayer.snapToServerPosition = false;
      if (masked.inSpecialAnimationWithPlayer.isPlayerDead)
      {
          if (masked.IsServer)
          {
              masked.playersKilled.Add((int) masked.inSpecialAnimationWithPlayer.playerClientId);
              NetworkObjectReference netObjectRef = RoundManager.Instance.SpawnEnemyGameObject(masked.GetGroundPosition(masked.playerRay.origin), masked.inSpecialAnimationWithPlayer.transform.eulerAngles.y, -1, masked.enemyType);
              NetworkObject networkObject;
              if (netObjectRef.TryGet(out networkObject))
              {
                  MaskedPlayerEnemy component = networkObject.GetComponent<MaskedPlayerEnemy>();
                  component.SetSuit(masked.inSpecialAnimationWithPlayer.currentSuitID);
                  component.mimickingPlayer = masked.inSpecialAnimationWithPlayer;
                  component.SetEnemyOutside(!inFactory);
                  masked.inSpecialAnimationWithPlayer.redirectToEnemy = component;
                  if (masked.inSpecialAnimationWithPlayer.deadBody != null)
                      masked.inSpecialAnimationWithPlayer.deadBody.DeactivateBody(false);
              }
              masked.CreateMimicClientRpc(netObjectRef, inFactory, (int) masked.inSpecialAnimationWithPlayer.playerClientId);
          }
          masked.FinishKillAnimation(true);
          yield break;
      }
      masked.FinishKillAnimation(true);
      CFEnemyAI.SetEnemyStunnedAudioless(masked, true, 1.4f);
    }
    else
      masked.FinishKillAnimation();
  }
}
