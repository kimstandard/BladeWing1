using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float swingForce = 10f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public bool isGrounded = false;
    public void SetIsGrounded(bool value) { isGrounded = value; }

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public Transform wallCheck;
    public float wallCheckDistance;
    //public LayerMask wallLayer;   //groundLayer로 통합
    bool isWall;
    bool isWallTop;

    public float walkSoundInterval = 0.4f;
    private float walkSoundTimer;

    private Grappling grappling;
    private Animator anim;
    private PlayerHealth playerHealth;

    private float lastMoveDirection = 1f;    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        grappling = GetComponent<Grappling>(); // FSM 버전 사용
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth.isDead) {  return; }
        if ( DialogueManager.Instance.IsDialogueActive)
        {
            rb.velocity = new Vector2(0, rb.velocity.y); // 가로 속도 0으로
            anim.SetBool("isWalking", false);            // 걷기 애니메이션 중지
            return;
        }
        float moveInput = Input.GetAxisRaw("Horizontal");

        // 마지막 방향 저장 및 스프라이트 방향 반전
        if (moveInput != 0)
        {
            lastMoveDirection = moveInput;
            spriteRenderer.flipX = moveInput < 0;
        }

        //사운드
        if (isGrounded && moveInput != 0)
        {
            walkSoundTimer -= Time.deltaTime;
            if (walkSoundTimer <= 0f)
            {
                SoundManager.Instance.PlaySFX(0); 
                walkSoundTimer = walkSoundInterval;
            }
        }
        else
        {
            walkSoundTimer = 0f;
        }

        // 이동 애니메이션 설정
        anim.SetBool("isWalking", moveInput != 0 && isGrounded);

        // 땅에 닿아 있는지 체크
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        

        // 점프 입력
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            SoundManager.Instance.PlaySFX(1);
        }

        isWall = Physics2D.Raycast(wallCheck.position, Vector2.right * lastMoveDirection, wallCheckDistance, groundLayer);
        //isWallTop = Physics2D.Raycast(wallCheck.position, Vector2.up, wallCheckDistance + 0.2f, groundLayer);
        anim.SetBool("isSliding", isWall);

        if (isWall || isWallTop)
        {
            moveInput = 0;

            rb.velocity = new Vector2(0, 0);
            rb.gravityScale = 0;

            if (Input.GetAxis("Jump") != 0 && isWall)
            {
                rb.velocity = new Vector2(-lastMoveDirection * jumpForce, jumpForce);
                anim.SetBool("Jump", !isGrounded && !isWall);
                spriteRenderer.flipX = !spriteRenderer.flipX;
                lastMoveDirection = -lastMoveDirection;
            }
            else if(Input.GetAxis("Jump") != 0 && isWallTop)
            {
                rb.velocity = new Vector2(0, -1);
                rb.gravityScale = 0;                
            }
        }
        else
        {
            rb.gravityScale = 1;
        }

        // 그래플링 상태면 스윙 처리
        if (grappling.currentState == Grappling.GrappleState.Hooked)
        {
            rb.AddForce(new Vector2(moveInput * swingForce, 0), ForceMode2D.Force);
        }
        else
        {
            // 평상시 이동
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }

    }
}
