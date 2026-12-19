using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHp = 5;
    [SerializeField]
    private float invincibleTime = 0.8f;
    [SerializeField]
    private float blinkInterval = 0.1f;

    private int hp;
    private float invincibleUntil;
    private SpriteRenderer spriteRenderer;

    public int Hp => hp;
    public int MaxHp => maxHp;
    public bool IsDead => hp <= 0;
    private void Awake()
    {
        hp = maxHp;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void TakeDamage(int damage)
    {
        if (IsDead || Time.time < invincibleUntil) return;

        hp = Mathf.Max(hp - damage, 0);
        invincibleUntil = Time.time + invincibleTime;
        SoundManager.Instance.PlayPlayerHurt();
        Debug.Log("피격! 남은 체력: " + hp);
        StartCoroutine(Blink());

        if (IsDead) Die();
    }

    public void SetInvincible(float seconds)
    {
        invincibleUntil = Mathf.Max(invincibleUntil, Time.time + seconds);
    }
    public bool IsInvincible => Time.time < invincibleUntil;
    private void Die()
    {
        Debug.Log("패배");
        StopAllCoroutines();   // 깜빡임 중단
        SetAlpha(1f);
        GetComponent<PlayerMove>().enabled = false;
        GetComponent<PlayerCombat>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        PatternStopper.StopAll();
        GetComponent<Animator>().SetTrigger("Die");
        if (EndScreen.Instance != null) EndScreen.Instance.Show(false);
    }
    private IEnumerator Blink()
    {
        float endTime = invincibleUntil;

        while (Time.time < endTime)
        {
            SetAlpha(0.3f);
            yield return new WaitForSeconds(blinkInterval);
            SetAlpha(1f);
            yield return new WaitForSeconds(blinkInterval);
        }

        SetAlpha(1f);
    }

    private void SetAlpha(float alpha)
    {
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}
