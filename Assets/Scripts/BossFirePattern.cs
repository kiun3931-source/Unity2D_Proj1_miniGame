using System.Collections;
using UnityEngine;


public class BossFirePattern : MonoBehaviour
{
    [SerializeField] 
    private BossAttack firePrefab;
    [SerializeField]
    private Transform player;
    [SerializeField] 
    private float cooldown = 6f;
    [SerializeField]
    private float castTime = 0.5f;
    [SerializeField] 
    private float spawnOffsetX = 0.6f;
    private void Start()
    {
        StartCoroutine(FireLoop());
    }
    private IEnumerator FireLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown - castTime);
            yield return new WaitUntil(() => !MapPatternLock.UltimateActive);

            float side = player.position.x < transform.position.x ? -1f : 1f;
            float fireY = player.position.y;
            GetComponent<SpriteRenderer>().flipX = side < 0f;

            GetComponent<Animator>().SetTrigger("Attack");
            yield return new WaitForSeconds(castTime);   // 시전 동작이 나오는 시간

            Vector3 position = new Vector3(
                transform.position.x + side * spawnOffsetX, fireY, 0f);

            BossAttack fire = Instantiate(firePrefab, position, Quaternion.identity);
            fire.Launch(new Vector2(side, 0f));
        }
    }
    public void StopPattern()
    {
        StopAllCoroutines();
    }
}
