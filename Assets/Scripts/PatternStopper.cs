using UnityEngine;

public static class PatternStopper
{
    public static void StopAll()
    {
        BossFirePattern fire = Object.FindFirstObjectByType<BossFirePattern>();
        if (fire != null) fire.StopPattern();

        BossUltimatePattern ultimate = Object.FindFirstObjectByType<BossUltimatePattern>();
        if (ultimate != null) ultimate.StopPattern();

        MapSafeZonePattern safeZone = Object.FindFirstObjectByType<MapSafeZonePattern>();
        if (safeZone != null) safeZone.StopPattern();

        MapColumnPattern column = Object.FindFirstObjectByType<MapColumnPattern>();
        if (column != null) column.StopPattern();

        // 날아가는 불도 모두 제거
        foreach (BossAttack attack in Object.FindObjectsByType<BossAttack>(FindObjectsSortMode.None))
            Object.Destroy(attack.gameObject);
    }
}
