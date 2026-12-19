using UnityEngine;

public static class MapPatternLock
{
    public static bool Busy;
    public static bool UltimateActive;     // 궁극기 진행 중
    public static float NextAllowedTime;   // 이 시간 이후에만 다음 패턴 시작 가능

    // Play를 누를 때마다 값을 초기화 (Reload Domain이 꺼져 있어도 안전)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetValues()
    {
        Busy = false;
        UltimateActive = false;
        NextAllowedTime = 0f;
    }

    // 패턴이 끝날 때 호출 (잠금 해제 + 대기시간 시작)
    public static void Release(float gap)
    {
        Busy = false;
        NextAllowedTime = Time.time + gap;
    }
}