using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("패링")]
    [SerializeField] private float parryWindow = 0.5f;
    [SerializeField] private float successCooldown = 0.5f;
    [SerializeField] private float failCooldown = 6f;

    [Header("궁극기")]
    [SerializeField] private BossHealth boss;
    [SerializeField] private int ultimateDamage = 10;
    [SerializeField] private int ultimateNeedStack = 3;
    [SerializeField] private float ultimateHitDelay = 0.3f;
    [SerializeField] private float ultimateDuration = 0.8f;

    private PlayerHealth health;
    private Animator animator;
    private int stack;
    private bool isParrying;
    private bool isCasting;
    private float parryEndTime;
    private float nextParryTime;
    private float currentParryCooldown = 1f;

    // UI에서 읽는 값
    public int Stack => stack;
    public int UltimateNeedStack => ultimateNeedStack;
    public float ParryCooldownRemaining => Mathf.Max(0f, nextParryTime - Time.time);
    public float ParryCooldownTotal => currentParryCooldown;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (health.IsDead || isCasting) return;

        if (isParrying && Time.time > parryEndTime)
        {
            ParryFail();
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isParrying && Time.time >= nextParryTime)
        {
            isParrying = true;
            parryEndTime = Time.time + parryWindow;
            animator.SetTrigger("Parry");
        }

        if (Input.GetKeyDown(KeyCode.S) && stack >= ultimateNeedStack)
        {
            StartCoroutine(Ultimate());
        }
    }

    public void ReceiveAttack(bool canParry = true, int damage = 1)
    {
        if (health.IsDead || health.IsInvincible) return;

        if (canParry && isParrying && Time.time <= parryEndTime)
        {
            ParrySuccess();
        }
        else
        {
            if (isParrying) ParryFail();
            stack = 0;
            health.TakeDamage(damage);
        }
    }

    private void ParrySuccess()
    {
        isParrying = false;
        stack = Mathf.Min(stack + 1, ultimateNeedStack);
        SoundManager.Instance.PlayParry();
        currentParryCooldown = successCooldown;
        nextParryTime = Time.time + successCooldown;
        health.SetInvincible(0.15f);
        Debug.Log("패링 성공! 스택: " + stack);
    }

    private void ParryFail()
    {
        isParrying = false;
        stack = 0;
        currentParryCooldown = failCooldown;
        nextParryTime = Time.time + failCooldown;
        Debug.Log("패링 실패! " + failCooldown + "초 동안 사용 불가");
    }

    private IEnumerator Ultimate()
    {
        isCasting = true;
        isParrying = false;
        stack = 0;
        health.SetInvincible(ultimateDuration);
        animator.SetTrigger("Ultimate");
        SoundManager.Instance.PlayUltimate();

        yield return new WaitForSeconds(ultimateHitDelay);
        boss.TakeDamage(ultimateDamage);

        yield return new WaitForSeconds(ultimateDuration - ultimateHitDelay);
        isCasting = false;
    }
}
