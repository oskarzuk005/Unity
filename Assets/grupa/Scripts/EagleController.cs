using System.Collections;
using UnityEngine;

public class EagleController : MonoBehaviour
{
    [Range(0.1f, 17.0f)] [SerializeField] private float moveRange = 1.0f;
    [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;

    private float startPositionX;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool isMovingRight = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPositionX = this.transform.position.x;
    }

    void Update()
    {
        if (isMovingRight)
        {
            if (transform.position.x < startPositionX + moveRange)
            {
                MoveRight();
            }
            else
            {
                isMovingRight = false;
                MoveLeft();
            }
        }
        else
        {
            if (transform.position.x > startPositionX - moveRange)
            {
                MoveLeft();
            }
            else
            {
                isMovingRight = true;
                MoveRight();
            }
        }
    }

    void MoveRight()
    {
        transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = true;
    }

    void MoveLeft()
    {
        transform.Translate(-Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = false;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (col.gameObject.transform.position.y > this.transform.position.y)
            {
                animator.SetBool("isDead", true);
                StartCoroutine(KillOnAnimationEnd());
            }
        }
    }

    IEnumerator KillOnAnimationEnd()
    {
        yield return new WaitForSeconds(0.75f);
        gameObject.SetActive(false);
    }
}