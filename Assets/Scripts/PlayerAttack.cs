using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("공격")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float hitDelay = 0.2f;   // 키를 누른 뒤 칼이 닿는 시점

    [Header("공격 범위")]
    [SerializeField] private Vector2 attackOffset = new Vector2(0.6f, 0f);
    [SerializeField] private Vector2 attackSize = new Vector2(1.2f, 0.8f);

    private PlayerHealth health;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime;
    public float CooldownRemaining => Mathf.Max(0f, nextAttackTime - Time.time);
    public float CooldownTotal => attackCooldown;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (health.IsDead) return;

        if (Input.GetKeyDown(KeyCode.A) && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            animator.SetTrigger("Attack");
            StartCoroutine(Hit());
        }
    }

    private IEnumerator Hit()
    {
        yield return new WaitForSeconds(hitDelay);

        Collider2D[] targets = Physics2D.OverlapBoxAll(GetAttackCenter(), attackSize, 0f);
        foreach (Collider2D target in targets)
        {
            if (target.TryGetComponent(out BossHealth boss))
            {
                boss.TakeDamage(damage);
                SoundManager.Instance.PlayAttackHit();
            }
        }
    }

    // 바라보는 방향에 따라 공격 범위의 위치가 바뀜
    private Vector2 GetAttackCenter()
    {
        float side = spriteRenderer.flipX ? -1f : 1f;
        return (Vector2)transform.position + new Vector2(attackOffset.x * side, attackOffset.y);
    }

    // Scene 창에서 공격 범위 확인용 (Player 선택 시)
    private void OnDrawGizmosSelected()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(GetAttackCenter(), attackSize);
    }
}
