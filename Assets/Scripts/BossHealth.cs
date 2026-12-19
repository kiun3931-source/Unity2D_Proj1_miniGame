using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    private int hp;

    public int Hp => hp;
    public int MaxHp => maxHp;
    public bool IsDead => hp <= 0;

    private void Awake()
    {
        hp = maxHp;
    }
    public void TakeDamage(int damage)
    {
        if (IsDead) return;   // 이미 죽었으면 무시

        hp = Mathf.Max(hp - damage, 0);
        Debug.Log("보스 체력: " + hp);

        if (IsDead) Die();    // 체력이 0이 된 바로 그 공격에서 죽음
    }
    private void Die()
    {
        Debug.Log("승리");
        PatternStopper.StopAll();
        GetComponent<Animator>().SetTrigger("Die");
        if (EndScreen.Instance != null) EndScreen.Instance.Show(true);
    }
}
