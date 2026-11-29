using GameNetcodeStuff;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public class CFLandmine
{
    public static void SpawnExplosionExtraFeatures(
    Vector3 explosionPosition,
    bool spawnExplosionEffect = false,
    float killRange = 1f,
    float damageRange = 1f,
    int nonLethalDamage = 50,
    float physicsForce = 0.0f,
    GameObject overridePrefab = null,
    bool goThroughCar = false,
    CauseOfDeath causeOfDeath = CauseOfDeath.Blast,
    int deathAnimation = 0)
  {
    if (spawnExplosionEffect)
      (!(overridePrefab != null) ? Object.Instantiate<GameObject>(StartOfRound.Instance.explosionPrefab, explosionPosition, Quaternion.Euler(-90f, 0.0f, 0.0f), RoundManager.Instance.mapPropsContainer.transform) : Object.Instantiate(overridePrefab, explosionPosition, Quaternion.identity, RoundManager.Instance.mapPropsContainer.transform)).SetActive(true);
    float num1 = Vector3.Distance(GameNetworkManager.Instance.localPlayerController.transform.position, explosionPosition);
    if (num1 < 14.0)
      HUDManager.Instance.ShakeCamera(ScreenShakeType.Big);
    else if (num1 < 25.0)
      HUDManager.Instance.ShakeCamera(ScreenShakeType.Small);
    bool flag = false;
    Collider[] colliderArray = Physics.OverlapSphere(explosionPosition, damageRange, 2621448, QueryTriggerInteraction.Collide);
    RaycastHit hitInfo;
    for (int index = 0; index < colliderArray.Length; ++index)
    {
      float distance = Vector3.Distance(explosionPosition, colliderArray[index].transform.position);
      if (!Physics.Linecast(explosionPosition, colliderArray[index].transform.position + Vector3.up * 0.3f, out hitInfo, 1073742080 /*0x40000100*/, QueryTriggerInteraction.Ignore) || (goThroughCar || hitInfo.collider.gameObject.layer != 30) && distance <= 4.0)
      {
        if (colliderArray[index].gameObject.layer == 3 && !flag)
        {
          PlayerControllerB component = colliderArray[index].gameObject.GetComponent<PlayerControllerB>();
          if (component != null && component.IsOwner)
          {
            flag = true;
            if (distance < (double) killRange)
            {
              Vector3 bodyVelocity = Vector3.Normalize(component.gameplayCamera.transform.position - explosionPosition) * 80f / Vector3.Distance(component.gameplayCamera.transform.position, explosionPosition);
              component.KillPlayer(bodyVelocity, causeOfDeath: causeOfDeath, deathAnimation: deathAnimation);
            }
            else if (distance < (double) damageRange)
            {
              Vector3 force = Vector3.Normalize(component.gameplayCamera.transform.position - explosionPosition) * 80f / Vector3.Distance(component.gameplayCamera.transform.position, explosionPosition);
              component.DamagePlayer(nonLethalDamage, causeOfDeath: causeOfDeath, deathAnimation: deathAnimation, force: force);
            }
          }
        }
        else if (colliderArray[index].gameObject.layer == 21)
        {
          Landmine componentInChildren = colliderArray[index].gameObject.GetComponentInChildren<Landmine>();
          if (componentInChildren != null && !componentInChildren.hasExploded && distance < 6.0)
            componentInChildren.StartCoroutine(componentInChildren.TriggerOtherMineDelayed(componentInChildren));
        }
        else if (colliderArray[index].gameObject.layer == 19)
        {
          EnemyAICollisionDetect componentInChildren = colliderArray[index].gameObject.GetComponentInChildren<EnemyAICollisionDetect>();
          if (componentInChildren != null && componentInChildren.mainScript.IsOwner && distance < 4.5)
          {
            componentInChildren.mainScript.HitEnemyOnLocalClient(6);
            componentInChildren.mainScript.HitFromExplosion(distance);
          }
        }
      }
    }
    PlayerControllerB playerController = GameNetworkManager.Instance.localPlayerController;
    if (physicsForce > 0.0 && Vector3.Distance(playerController.transform.position, explosionPosition) < 35.0 && !Physics.Linecast(explosionPosition, playerController.transform.position + Vector3.up * 0.3f, out hitInfo, 256 /*0x0100*/, QueryTriggerInteraction.Ignore))
    {
      float num2 = Vector3.Distance(playerController.transform.position, explosionPosition);
      Vector3 vector3 = Vector3.Normalize(playerController.transform.position + Vector3.up * num2 - explosionPosition) / (num2 * 0.35f) * physicsForce;
      if (vector3.magnitude > 2.0)
      {
        if (vector3.magnitude > 10.0)
          playerController.CancelSpecialTriggerAnimations();
        if (!playerController.inVehicleAnimation || (playerController.externalForceAutoFade + vector3).magnitude > 50.0)
          playerController.externalForceAutoFade += vector3;
      }
    }
    VehicleController objectOfType = Object.FindObjectOfType<VehicleController>();
    if (objectOfType != null && !objectOfType.magnetedToShip && physicsForce > 0.0 && Vector3.Distance(objectOfType.transform.position, explosionPosition) < 35.0)
      objectOfType.mainRigidbody.AddExplosionForce(physicsForce * 50f, explosionPosition, 12f, 3f, ForceMode.Impulse);
    int num3 = ~LayerMask.GetMask("Room");
    int layerMask = ~LayerMask.GetMask("Colliders");
    foreach (Component component1 in Physics.OverlapSphere(explosionPosition, 10f, layerMask))
    {
      Rigidbody component2 = component1.GetComponent<Rigidbody>();
      if (component2 != null)
        component2.AddExplosionForce(70f, explosionPosition, 10f);
    }
  }
}
