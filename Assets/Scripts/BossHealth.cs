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
        if (IsDead) return;

        hp = Mathf.Max(hp - damage, 0);
        Debug.Log("보스 체력: " + hp);

        if (IsDead) Debug.Log("승리");
    }
}
