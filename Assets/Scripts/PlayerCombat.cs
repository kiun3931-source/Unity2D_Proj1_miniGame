using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] 
    private float parryWindow = 0.2f;
    [SerializeField]
    private float successCooldown = 0.5f;
    [SerializeField] 
    private float failCooldown = 6f;

    private PlayerHealth health;
    private Animator animator;
    private int stack;
    private bool isParrying;
    private float parryEndTime;
    private float nextParryTime;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        // 헛친 경우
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
            // 패링 중에 패링할 수 없는 공격을 맞은 경우도 실패로 처리
            if (isParrying) ParryFail();
            stack = 0;
            health.TakeDamage(damage);
        }
    }

    private void ParrySuccess()
    {
        isParrying = false;
        stack = Mathf.Min(stack + 1, 3);
        nextParryTime = Time.time + successCooldown;
        health.SetInvincible(0.15f);
        Debug.Log("패링 성공! 스택: " + stack);
    }

    private void ParryFail()
    {
        isParrying = false;
        stack = 0;
        nextParryTime = Time.time + failCooldown;
        Debug.Log("패링 실패! " + failCooldown + "초 동안 사용 불가");
    }
}
