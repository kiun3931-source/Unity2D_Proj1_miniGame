using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private float parryWindow = 0.2f;
    [SerializeField] private float missCooldown = 0.4f;
    [SerializeField] private int hp = 5;

    private int stack;
    private bool isParrying;
    private float parryEndTime;
    private float nextParryTime;

    private void Update()
    {
        // 헛친 경우
        if (isParrying && Time.time > parryEndTime)
        {
            isParrying = false;
            stack = 0;
            nextParryTime = Time.time + missCooldown;
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isParrying && Time.time >= nextParryTime)
        {
            isParrying = true;
            parryEndTime = Time.time + parryWindow;
        }
    }

    public void ReceiveAttack()
    {
        if (hp <= 0) return;

        if (isParrying && Time.time <= parryEndTime)
        {
            isParrying = false;
            stack = Mathf.Min(stack + 1, 3);
            Debug.Log("패링 성공! 스택: " + stack);
        }
        else
        {
            isParrying = false;
            stack = 0;
            hp--;
            Debug.Log("피격! 남은 체력: " + hp);
        }
    }
}
