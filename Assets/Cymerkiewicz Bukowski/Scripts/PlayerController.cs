// Autorzy:     Piotr Cymerkiewicz- 211417
//              Robert Bukowski - 171847

using UnityEngine;

namespace GameCymerkiewiczBukowski
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Parameters")]
        [Range(0.1f, 17.0f)][SerializeField] private float moveSpeed = 0.6f;
        [Range(0.1f, 17.0f)][SerializeField] private float jumpForce = 6.0f;
        [SerializeField] private LayerMask groundLayer;
        private Rigidbody2D rb2D;


        [SerializeField] private float rayLength = 0.6f;

        private Animator animator;
        private bool isRunning = false;

        private SpriteRenderer spriteRenderer;

        private Vector2 startPosition;

        private int health = 3;

        bool IsGrounded()
        {
            return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
        }

        void Jump()
        {
            if (IsGrounded())
            {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                Debug.Log("JUMP!!!");
            }
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("LevelExit"))
                Debug.Log("GAME OVER!");
            else if (col.CompareTag("LevelFall"))
                Debug.Log("SPADLES!");

            else if (col.CompareTag("Bonus"))
            {
                Debug.Log("BONUS!");
                GameManager.instance.AddPoints(10);
                col.gameObject.SetActive(false);
            }
            else if (col.CompareTag("Enemy"))
            {
                if (transform.position.y > col.gameObject.transform.position.y)
                {
                    Debug.Log("ENEMY KILLED");
                }
                else
                {
                    Debug.Log("YOU DIED!");
                    this.transform.position = startPosition;
                    health--;
                    Debug.LogFormat("Zostalo zyc: {0}", health);
                }
            }
            else if (col.CompareTag("Heart"))
            {
                Debug.Log("+1 HP!");
                health++;
                col.gameObject.SetActive(false);
                Debug.LogFormat("Zostalo zyc: {0}", health);
            }
        }

        private void Awake()
        {
            rb2D = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPosition = transform.position;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (GameManager.instance.currentGameState == GameState.GS_GAME)
            {
                isRunning = false;

                // movement left - right
                if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                {
                    transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
                    spriteRenderer.flipX = false;
                    isRunning = true;
                }
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                {
                    transform.Translate(Time.deltaTime * -moveSpeed, 0.0f, 0.0f, Space.World);
                    spriteRenderer.flipX = true;
                    isRunning = true;
                }
                // jump
                if (Input.GetKeyDown(KeyCode.Space))
                    Jump();

                if (Input.GetMouseButtonDown(0))
                {
                    Jump();
                }



                animator.SetBool("isGrounded", IsGrounded());
                animator.SetBool("isRunning", isRunning);

                Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.black, 0.33f, false);
            }
        }
    }
}