using UnityEngine;

public class EagleController : MonoBehaviour
{
    [Range(0.1f, 17.0f)] [SerializeField] private float moveRange = 1.0f;
    private float startPositionX;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;
    private bool isMovingRight = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isMovingRight)
        {
            if (startPositionX > (startPositionX + moveRange))
            {
                MoveRight();
            }
            else
            {
                isMovingRight = true;
                MoveLeft();

            }
        } else
        {
            if (startPositionX < startPositionX - moveRange)
            {
                MoveLeft();
            } else
            {
                isMovingRight = false;
                MoveRight();
            }
        }
    }
    void Awake()
    {
        //rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPositionX = this.transform.position.x;
    }
    void MoveRight()
    {
        transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = false;
    }
    void MoveLeft()
    {
        transform.Translate(-Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = true;
    }
}
