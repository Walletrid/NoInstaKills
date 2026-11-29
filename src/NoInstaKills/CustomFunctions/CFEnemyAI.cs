using GameNetcodeStuff;

namespace NoInstaKills.CustomFunctions;

public static class CFEnemyAI
{
    public static void SetEnemyStunnedAudioless(EnemyAI enemy, bool setToStunned, float setToStunTime = 1f, PlayerControllerB setStunnedByPlayer = null)
    {
        if (NoInstaKillsConfig.DebugLogs.Value)
            Plugin.Log.LogDebug("Set enemy stunned called!");
        if (enemy.isEnemyDead || !enemy.enemyType.canBeStunned)
            return;
        if (setToStunned)
        {
            if (enemy.postStunInvincibilityTimer >= 0.0)
                return;
            enemy.stunnedByPlayer = setStunnedByPlayer;
            enemy.postStunInvincibilityTimer = 0.5f;
            enemy.stunNormalizedTimer = setToStunTime;
        }
        else
        {
            enemy.stunnedByPlayer = null;
            if (enemy.stunNormalizedTimer <= 0.0)
                return;
            enemy.stunNormalizedTimer = 0.0f;
        }
    }
}
