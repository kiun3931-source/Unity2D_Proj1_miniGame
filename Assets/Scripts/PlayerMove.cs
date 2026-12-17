using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private float speed = 4f;
    [SerializeField]
    private float jumpPower = 9f;
    [SerializeField]
    private LayerMask groundLayer;

    private Rigidbody2D rigidBody;
    private Collider2D bodycollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float move;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        bodycollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        move = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) move -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) move += 1f;

        bool jumpPressed = Input.GetKeyDown(KeyCode.LeftAlt);
        if (jumpPressed && bodycollider.IsTouchingLayers(groundLayer))
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpPower);
        }

        if (move != 0f) spriteRenderer.flipX = move < 0f;
        animator.SetBool("isRunning", move != 0f);
    }

    private void FixedUpdate()
    {
        rigidBody.linearVelocity = new Vector2(move * speed, rigidBody.linearVelocity.y);
    }

}
