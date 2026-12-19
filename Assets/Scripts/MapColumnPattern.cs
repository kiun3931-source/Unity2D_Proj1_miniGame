using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapColumnPattern : MonoBehaviour
{
    [Header("연결")]
    [SerializeField] private PlayerCombat player;

    [Header("시간 (초)")]
    [SerializeField] private float firstDelay = 12f;
    [SerializeField] private float cooldown = 15f;
    [SerializeField] private float warningTime = 3f;
    [SerializeField] private float dangerTime = 0.7f;
    [SerializeField] private float gapBetweenPatterns = 2f;

    [Header("영역")]
    [SerializeField] private Rect mapArea = new Rect(-4.62f, -2.45f, 9.24f, 5.05f);
    [SerializeField] private int columnCount = 6;
    [SerializeField] private int dangerColumnCount = 3;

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

    private void OnDisable()
    {
        MapPatternLock.Busy = false;
    }

    private IEnumerator PatternLoop()
    {
        yield return new WaitForSeconds(firstDelay);

        while (true)
        {
            // 다른 맵 패턴이 진행 중이면 끝날 때까지 기다림
            yield return new WaitUntil(() => !MapPatternLock.Busy && Time.time >= MapPatternLock.NextAllowedTime);
            MapPatternLock.Busy = true;

            List<Rect> dangers = GetDangerColumns();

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

    // 6칸 중 랜덤으로 위험 칸 고르기
    private List<Rect> GetDangerColumns()
    {
        List<int> indices = new List<int>();
        for (int i = 0; i < columnCount; i++) indices.Add(i);

        // 섞기
        for (int i = indices.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = indices[i];
            indices[i] = indices[j];
            indices[j] = temp;
        }

        float columnWidth = mapArea.width / columnCount;
        List<Rect> result = new List<Rect>();
        for (int k = 0; k < dangerColumnCount && k < indices.Count; k++)
        {
            float x = mapArea.xMin + indices[k] * columnWidth;
            result.Add(new Rect(x, mapArea.yMin, columnWidth, mapArea.height));
        }
        return result;
    }

    private SpriteRenderer GetRenderer(int index)
    {
        while (zoneRenderers.Count <= index)
        {
            GameObject zone = new GameObject("ColumnZone" + zoneRenderers.Count);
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
            zone.Expand(-0.05f);
            if (zone.Intersects(playerCollider.bounds)) return true;
        }
        return false;
    }

    // Scene 창에서 영역 확인용
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(mapArea.center, new Vector3(mapArea.width, mapArea.height, 0f));

        float columnWidth = mapArea.width / columnCount;
        Gizmos.color = Color.cyan;
        for (int i = 1; i < columnCount; i++)
        {
            float x = mapArea.xMin + i * columnWidth;
            Gizmos.DrawLine(new Vector3(x, mapArea.yMin, 0f), new Vector3(x, mapArea.yMax, 0f));
        }
    }
    public void StopPattern()
    {
        StopAllCoroutines();
        Hide();
        MapPatternLock.Busy = false;
    }
}