using UnityEngine;


namespace grupa
{    
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header( "Movement parameters" )]
    [Range( 0.1f, 17.0f )] [SerializeField] private float moveSpeed = 0.6f;
    [Range( 0.1f, 17.0f )] [SerializeField] private float jumpForce = 6.0f;
    [SerializeField] private LayerMask groundLayer;
    private Animator animator;
    private bool isRunning = false;
    private SpriteRenderer spriteRenderer;

    const float rayLength = 1.5f;

    private Rigidbody2D rb2D;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isRunning = false;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            isRunning = true;
            transform.Translate( Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World );
            spriteRenderer.flipX = false;
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            isRunning = true;
            transform.Translate( -Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World );
            spriteRenderer.flipX = true;

            }
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        Debug.DrawRay(transform.position, Vector2.down * rayLength, Color.white, 0.33f, false);

        animator.SetBool("isGrounded", IsGrounded());
        animator.SetBool("isRunning", isRunning);
    }

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    bool IsGrounded()
    {
        return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
    }

    void Jump()
    {        
        if(IsGrounded())
        {
            Debug.Log("Jumping");
            rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("LevelExit"))
        {
            Debug.Log("Game Over");
        }
        if (col.CompareTag("LevelFall"))
        {
            Debug.Log("Fell off the map");
        }
        if (col.CompareTag("Bonus"))
        {
                Debug.Log("Bonusik");
                col.gameObject.SetActive(false);
        }
    }
}

}
