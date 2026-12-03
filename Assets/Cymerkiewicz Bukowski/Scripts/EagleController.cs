using UnityEngine;
using System.Collections;

public class EagleController : MonoBehaviour
{

    [Header("Movement Parameters")]
    [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float startPositionX;

    [SerializeField] private float moveRange = 1.0f;

    private bool isMovingRight = true;

    private void Awake()
    {
        // rb2D = GetComponent<Rigidbody2D>();
        startPositionX = this.transform.position.x;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void MoveRight()
    {
        transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = true;
    }

    void MoveLeft()
    {
        transform.Translate(Time.deltaTime * -moveSpeed, 0.0f, 0.0f, Space.World);
        spriteRenderer.flipX = false;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isMovingRight)
        {
            if (this.transform.position.x <= startPositionX + moveRange)
            {
                MoveRight();
            }
            else
                isMovingRight = false;
        }
        else
        {
            if (this.transform.position.x >= startPositionX - moveRange)
            {
                MoveLeft();
            }
            else
                isMovingRight = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (transform.position.y < col.gameObject.transform.position.y)
            {
                animator.SetBool("isDead", true);
                StartCoroutine(KillOnAnimationEnd());
            }
            else
            {
            }
        }
    }

    IEnumerator KillOnAnimationEnd()
    {
        yield return new WaitForSeconds(0.75f);
        gameObject.SetActive(false);
    }
}
