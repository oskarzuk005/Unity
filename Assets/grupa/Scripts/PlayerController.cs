// Imię Nazwisko
using UnityEngine;

namespace grupa
{    
    public class NewMonoBehaviourScript : MonoBehaviour
    {
        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;
        [Range(0.1f, 17.0f)] [SerializeField] private float jumpForce = 6.0f;
        [SerializeField] private LayerMask groundLayer;
        private Animator animator;
        private bool isRunning = false;
        private SpriteRenderer spriteRenderer;
        private Vector2 startPosition;
        private int lives = 3;

        const float rayLength = 1.5f;

        private Rigidbody2D rb2D;

        void Start()
        {
            
        }

        void Update()
        {
            if (GameManager.instance.currentGameState != GameState.GS_GAME)
            {
                return;
            }

            isRunning = false;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                isRunning = true;
                transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
                spriteRenderer.flipX = false;
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                isRunning = true;
                transform.Translate(-Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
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
            startPosition = transform.position;
        }

        bool IsGrounded()
        {
            return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
        }

        void Jump()
        {        
            if (IsGrounded())
            {
                Debug.Log("Jumping");
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("LevelExit"))
            {
                Debug.Log("Level Completed!");
                GameManager.instance.LevelCompleted();
            }
            if (col.CompareTag("LevelFall"))
            {
                lives--;
                transform.position = startPosition;
                rb2D.linearVelocity = Vector2.zero;
                rb2D.angularVelocity = 0.0f;
                if (lives <= 0)
                {
                    Debug.Log("Game Over");
                    GameManager.instance.GameOver();
                }
                else
                {
                    Debug.LogFormat("Fell off the map! Remaining lives: {0}", lives);
                }
            }
            if (col.CompareTag("Bonus"))
            {
                GameManager.instance.AddPoints(10);
                col.gameObject.SetActive(false);
            }
            if (col.CompareTag("Heart"))
            {
                lives++;
                Debug.LogFormat("Extra life! Remaining lives: {0}", lives);
                col.gameObject.SetActive(false);
            }
            if (col.CompareTag("Enemy"))
            {
                if (transform.position.y > col.gameObject.transform.position.y)
                {
                    Debug.Log("Killed an enemy");
                }
                else
                {
                    lives--;
                    transform.position = startPosition;
                    rb2D.linearVelocity = Vector2.zero;
                    rb2D.angularVelocity = 0.0f;
                    if (lives <= 0)
                    {
                        Debug.Log("Game Over");
                        GameManager.instance.GameOver();
                    }
                    else
                    {
                        Debug.LogFormat("Lost a life! Remaining lives: {0}", lives);
                    }
                }
            }
        }
    }
}