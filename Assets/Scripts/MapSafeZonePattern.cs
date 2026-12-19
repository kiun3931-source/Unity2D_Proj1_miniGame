using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapSafeZonePattern : MonoBehaviour
{
    [Header("연결")]
    [SerializeField] private PlayerCombat player;

    [Header("시간 (초)")]
    [SerializeField] private float firstDelay = 5f;
    [SerializeField] private float cooldown = 12f;
    [SerializeField] private float warningTime = 3f;
    [SerializeField] private float dangerTime = 0.7f;
    [SerializeField] private float gapBetweenPatterns = 2f;

    [Header("영역 (X, Y, 가로, 세로)")]
    [SerializeField] private Rect mapArea = new Rect(-4.62f, -2.45f, 9.24f, 5.05f);
    [SerializeField]
    private Rect[] secondFloorSafe =
    {
        new Rect(-3.5f, -1.325f, 2f, 3.925f),  // 왼쪽 2층
        new Rect( 1.5f, -1.325f, 2f, 3.925f)   // 오른쪽 2층
    };
    [SerializeField]
    private Rect[] underPlatformSafe =
    {
        new Rect(-3.5f, -2.45f, 2f, 0.775f),   // 왼쪽 발판 밑
        new Rect( 1.5f, -2.45f, 2f, 0.775f)    // 오른쪽 발판 밑
    };

    [Header("표시")]
    [SerializeField] private Color warningColor = new Color(1f, 1f, 0f, 0.25f);
    [SerializeField] private Color dangerColor = new Color(1f, 0f, 0f, 0.3f);
    [SerializeField] private int sortingOrder = -2;

    private List<SpriteRenderer> zoneRenderers = new List<SpriteRenderer>();
    private Sprite square;
    private Collider2D playerCollider;

    private void Awake()
    {
        playerCollider = player.GetComponent<Collider2D>();

        Texture2D tex = Texture2D.whiteTexture;
        square = Sprite.Create(
            tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
    }

    private void Start()
    {
        StartCoroutine(PatternLoop());
    }

    private IEnumerator PatternLoop()
    {
        yield return new WaitForSeconds(firstDelay);

        while (true)
        {
            yield return new WaitUntil(() => !MapPatternLock.Busy && Time.time >= MapPatternLock.NextAllowedTime);
            MapPatternLock.Busy = true;

            // 2층 양쪽 또는 발판 밑 양쪽 중 랜덤
            Rect[] safes = Random.value < 0.5f ? secondFloorSafe : underPlatformSafe;
            List<Rect> dangers = GetDangerRects(safes);

            // 1. 사전 예고 (노랑)
            Show(dangers, warningColor);
            yield return new WaitForSeconds(warningTime);

            // 2. 공격 (빨강)
            Show(dangers, dangerColor);
            float endTime = Time.time + dangerTime;
            while (Time.time < endTime)
            {
                if (IsPlayerInDanger(dangers))
                    player.ReceiveAttack(false, 1);   // 패링 불가, 피해 1
                yield return null;
            }

            Hide();
            MapPatternLock.Release(gapBetweenPatterns);
            yield return new WaitForSeconds(cooldown);
        }
    }

    // 맵 전체에서 안전지대 두 곳을 뺀 사각형들 (두 안전지대는 높이가 같아야 함)
    private List<Rect> GetDangerRects(Rect[] safes)
    {
        Rect m = mapArea;
        float safeYMin = safes[0].yMin;
        float safeYMax = safes[0].yMax;

        List<Rect> result = new List<Rect>();
        AddIfValid(result, Rect.MinMaxRect(m.xMin, m.yMin, m.xMax, safeYMin));  // 아래 전체
        AddIfValid(result, Rect.MinMaxRect(m.xMin, safeYMax, m.xMax, m.yMax));  // 위 전체

        // 안전지대 사이사이의 빈 곳 (왼쪽 끝, 가운데, 오른쪽 끝)
        List<Rect> sorted = new List<Rect>(safes);
        sorted.Sort((a, b) => a.xMin.CompareTo(b.xMin));

        float cursor = m.xMin;
        foreach (Rect safe in sorted)
        {
            AddIfValid(result, Rect.MinMaxRect(cursor, safeYMin, safe.xMin, safeYMax));
            cursor = safe.xMax;
        }
        AddIfValid(result, Rect.MinMaxRect(cursor, safeYMin, m.xMax, safeYMax));

        return result;
    }

    private void AddIfValid(List<Rect> list, Rect r)
    {
        if (r.width > 0.001f && r.height > 0.001f) list.Add(r);
    }

    private SpriteRenderer GetRenderer(int index)
    {
        while (zoneRenderers.Count <= index)
        {
            GameObject zone = new GameObject("DangerZone" + zoneRenderers.Count);
            zone.transform.SetParent(transform);
            SpriteRenderer sr = zone.AddComponent<SpriteRenderer>();
            sr.sprite = square;
            sr.sortingOrder = sortingOrder;
            zoneRenderers.Add(sr);
        }
        return zoneRenderers[index];
    }

    private void Show(List<Rect> rects, Color color)
    {
        Hide();
        for (int i = 0; i < rects.Count; i++)
        {
            SpriteRenderer sr = GetRenderer(i);
            sr.gameObject.SetActive(true);
            sr.transform.position = new Vector3(rects[i].center.x, rects[i].center.y, 0f);
            sr.transform.localScale = new Vector3(rects[i].width, rects[i].height, 1f);
            sr.color = color;
        }
    }

    private void Hide()
    {
        foreach (SpriteRenderer sr in zoneRenderers)
            sr.gameObject.SetActive(false);
    }

    private bool IsPlayerInDanger(List<Rect> rects)
    {
        foreach (Rect r in rects)
        {
            Bounds zone = new Bounds(r.center, new Vector3(r.width, r.height, 10f));
            zone.Expand(-0.05f);   // 경계에 살짝 닿은 것은 피격으로 보지 않음
            if (zone.Intersects(playerCollider.bounds)) return true;
        }
        return false;
    }

    // Scene 창에서 영역 확인용 (오브젝트를 선택했을 때)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        DrawRect(mapArea);
        Gizmos.color = Color.green;
        foreach (Rect safe in secondFloorSafe) DrawRect(safe);
        Gizmos.color = Color.cyan;
        foreach (Rect safe in underPlatformSafe) DrawRect(safe);
    }

    private void DrawRect(Rect r)
    {
        Gizmos.DrawWireCube(r.center, new Vector3(r.width, r.height, 0f));
    }
    private void OnDisable()
    {
        MapPatternLock.Busy = false;
    }
    public void StopPattern()
    {
        StopAllCoroutines();
        Hide();
        MapPatternLock.Busy = false;
    }
}