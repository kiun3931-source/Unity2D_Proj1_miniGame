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
    private float spawnOffsetX = 0.6f;
    private void Start()
    {
        StartCoroutine(FireLoop());
    }

    private IEnumerator FireLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown);

            float side = player.position.x < transform.position.x ? -1f : 1f;
            GetComponent<SpriteRenderer>().flipX = side < 0f;

            Vector3 position = new Vector3(
                transform.position.x + side * spawnOffsetX, player.position.y, 0f);

            BossAttack fire = Instantiate(firePrefab, position, Quaternion.identity);
            fire.Launch(new Vector2(side, 0f));
        }
    }
}
