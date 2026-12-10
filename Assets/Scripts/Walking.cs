using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Walking : MonoBehaviour
{
    public float speed = 10f;
    public float jumpHeight = 10f;
    public int maxJumps = 2;
    public int health = 100;

    private Rigidbody2D rb;
    private int jumpCount = 0;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = rb.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
            jumpCount++;
        }

        if (moveX > 0)
        {
            spriteRenderer.flipX = false;
        }
        
        else if (moveX < 0)
        {
            spriteRenderer.flipX = true;
        }
            

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
        }

    }
}
