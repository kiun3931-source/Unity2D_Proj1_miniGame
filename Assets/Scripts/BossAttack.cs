using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;
    [SerializeField]
    private float lifeTime = 3f;

    private Vector2 direction = Vector2.right;

    public void Launch(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (direction.x < 0f ? -1f : 1f);
        transform.localScale = scale;
    }
    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerCombat player))
        {
            player.ReceiveAttack();
            Destroy(gameObject);
        }
    }
}
