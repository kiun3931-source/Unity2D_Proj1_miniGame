using UnityEngine;

public static class MapPatternLock
{
    public static bool Busy;
    public static float NextAllowedTime;   // 이 시간 이후에만 다음 패턴 시작 가능

    // 패턴이 끝날 때 호출 (잠금 해제 + 대기시간 시작)
    public static void Release(float gap)
    {
        Busy = false;
        NextAllowedTime = Time.time + gap;
    }
}