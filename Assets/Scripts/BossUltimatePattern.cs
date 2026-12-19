using System.Collections;
using UnityEngine;

public class BossUltimatePattern : MonoBehaviour
{
    [Header("연결")]
    [SerializeField] private PlayerCombat player;
    [SerializeField] private BossAttack firePrefab;

    [Header("시간 (초)")]
    [SerializeField] private float firstDelay = 20f;
    [SerializeField] private float cooldown = 30f;
    [SerializeField] private float castTime = 4f;        // 시전(예고) 시간
    [SerializeField] private float dangerTime = 3f;      // 빨간 공격 시간
    [SerializeField] private float tickInterval = 1f;    // 피해 간격
    [SerializeField] private float gapBetweenPatterns = 2f;

    [Header("영역")]
    [SerializeField] private Rect mapArea = new Rect(-4.62f, -2.45f, 9.24f, 5.05f);
    [SerializeField] private float safeWidth = 1.5f;     // 양쪽 안전지대 폭

    [Header("하늘에서 떨어지는 불")]
    [SerializeField] private int fireCount = 1;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private float fireSpawnY = 3.2f;
    [SerializeField] private float fireMargin = 0.4f;    // 안전지대 가장자리 여유

    [Header("표시")]
    [SerializeField] private Color warningColor = new Color(1f, 1f, 0f, 0.25f);
    [SerializeField] private Color dangerColor = new Color(1f, 0f, 0f, 0.3f);
    [SerializeField] private Color markColor = new Color(1f, 0.85f, 0f, 1f);
    [SerializeField] private Vector3 markOffset = new Vector3(0f, 1.8f, 0f);
    [SerializeField] private int zoneSortingOrder = -2;
    [SerializeField] private int markSortingOrder = 10;

    private Animator animator;
    private Collider2D playerCollider;
    private Sprite square;
    private SpriteRenderer zone;
    private GameObject mark;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerCollider = player.GetComponent<Collider2D>();

        Texture2D tex = Texture2D.whiteTexture;
        square = Sprite.Create(
            tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);

        // 예고/공격 구역
        GameObject zoneObj = new GameObject("UltimateZone");
        zoneObj.transform.SetParent(transform.parent);
        zone = zoneObj.AddComponent<SpriteRenderer>();
        zone.sprite = square;
        zone.sortingOrder = zoneSortingOrder;
        zoneObj.SetActive(false);

        // 느낌표 (사각형 2개로 만듦)
        mark = new GameObject("Exclamation");
        mark.transform.position = transform.position + markOffset;
        CreatePiece(mark.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.14f, 0.42f, 1f));
        CreatePiece(mark.transform, new Vector3(0f, -0.2f, 0f), new Vector3(0.14f, 0.14f, 1f));
        mark.SetActive(false);
    }

    private void CreatePiece(Transform parent, Vector3 pos, Vector3 scale)
    {
        GameObject piece = new GameObject("Piece");
        piece.transform.SetParent(parent);
        piece.transform.localPosition = pos;
        piece.transform.localScale = scale;
        SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = markColor;
        sr.sortingOrder = markSortingOrder;
    }

    private void Start()
    {
        StartCoroutine(PatternLoop());
    }

    private void OnDisable()
    {
        MapPatternLock.Busy = false;
        MapPatternLock.UltimateActive = false;
    }

    private void OnDestroy()
    {
        if (zone != null) Destroy(zone.gameObject);
        if (mark != null) Destroy(mark);
    }

    private IEnumerator PatternLoop()
    {
        yield return new WaitForSeconds(firstDelay);

        while (true)
        {
            // 맵 패턴이 끝나고 대기시간이 지나면 시작
            yield return new WaitUntil(() => !MapPatternLock.Busy && Time.time >= MapPatternLock.NextAllowedTime);
            MapPatternLock.Busy = true;             // 맵 패턴 금지
            MapPatternLock.UltimateActive = true;   // 보스 불 패턴 금지

            Rect danger = GetDangerRect();

            // 1. 시전: 모션 + 느낌표 + 노란 예고 + 하늘 불
            animator.SetTrigger("Attack2");
            mark.SetActive(true);
            ShowZone(danger, warningColor);
            yield return new WaitForSeconds(castTime);

            // 2. 공격: 빨간 구역, 1초마다 피해
            mark.SetActive(false);
            ShowZone(danger, dangerColor);
            StartCoroutine(DropFires());
            int ticks = Mathf.RoundToInt(dangerTime / tickInterval);
            for (int i = 0; i < ticks; i++)
            {
                if (IsPlayerInDanger(danger))
                    player.ReceiveAttack(false, 1);   // 패링 불가, 피해 1
                yield return new WaitForSeconds(tickInterval);
            }

            zone.gameObject.SetActive(false);
            MapPatternLock.UltimateActive = false;
            MapPatternLock.Release(gapBetweenPatterns);
            yield return new WaitForSeconds(cooldown);
        }
    }

    // 하늘에서 안전지대로 불 떨어뜨리기 (패링 가능)
    private IEnumerator DropFires()
    {
        for (int i = 0; i < fireCount; i++)
        {
            float x = GetFireX();
            BossAttack fire = Instantiate(
                firePrefab, new Vector3(x, fireSpawnY, 0f), Quaternion.Euler(0f, 0f, -90f));
            fire.Launch(Vector2.down);
            yield return new WaitForSeconds(fireInterval);
        }
    }

    // 플레이어와 가까운 쪽 안전지대 안의 x 위치
    private float GetFireX()
    {
        float x = player.transform.position.x;
        if (x < mapArea.center.x)
            return Mathf.Clamp(x, mapArea.xMin + fireMargin, mapArea.xMin + safeWidth - fireMargin);
        return Mathf.Clamp(x, mapArea.xMax - safeWidth + fireMargin, mapArea.xMax - fireMargin);
    }

    // 양쪽 안전지대를 뺀 가운데 전체
    private Rect GetDangerRect()
    {
        float left = mapArea.xMin + safeWidth;
        float right = mapArea.xMax - safeWidth;
        return new Rect(left, mapArea.yMin, right - left, mapArea.height);
    }

    private void ShowZone(Rect r, Color color)
    {
        zone.gameObject.SetActive(true);
        zone.transform.position = new Vector3(r.center.x, r.center.y, 0f);
        zone.transform.localScale = new Vector3(r.width, r.height, 1f);
        zone.color = color;
    }

    private bool IsPlayerInDanger(Rect r)
    {
        Bounds b = new Bounds(r.center, new Vector3(r.width, r.height, 10f));
        b.Expand(-0.05f);
        return b.Intersects(playerCollider.bounds);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(new Vector3(mapArea.xMin + safeWidth / 2f, mapArea.center.y, 0f),
            new Vector3(safeWidth, mapArea.height, 0f));
        Gizmos.DrawWireCube(new Vector3(mapArea.xMax - safeWidth / 2f, mapArea.center.y, 0f),
            new Vector3(safeWidth, mapArea.height, 0f));
    }
    public void StopPattern()
    {
        StopAllCoroutines();
        zone.gameObject.SetActive(false);
        mark.SetActive(false);
        MapPatternLock.Busy = false;
        MapPatternLock.UltimateActive = false;
    }
}