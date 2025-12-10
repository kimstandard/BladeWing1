using UnityEngine;

public class Grappling : MonoBehaviour
{
    public enum GrappleState { Idle, Firing, Returning, Hooked, Retracting }

    public GrappleState currentState = GrappleState.Idle;

    public LineRenderer line;
    public Transform hook;
    private DistanceJoint2D joint;

    public float hookSpeed = 60f;
    public float maxDistance = 8f;

    private Vector2 mouseDir;
    private Rigidbody2D hookRb;

    private Animator anim;
    private PlayerHealth playerHealth;
    private SpriteRenderer spriteRenderer;

    [Header("enemy")]
    private EnemyHealth hookedEnemy;
    private bool hasDamagedEnemy = false;

    [Header("boss")]
    private BossHealth hookedBoss;

    void Start()
    {
        joint = hook.GetComponent<DistanceJoint2D>();
        hookRb = hook.GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        line.positionCount = 2;
        line.startWidth = line.endWidth = 0.05f;
        line.useWorldSpace = true;

        hook.gameObject.SetActive(false);
        joint.enabled = false;
    }

    void Update()
    {
        if (playerHealth.isDead) { return; }
        if (DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }
        // 항상 라인 위치 업데이트
        line.SetPosition(0, transform.position);
        line.SetPosition(1, hook.position);

        switch (currentState)
        {
            case GrappleState.Idle:
                if (Input.GetMouseButtonDown(0))
                    FireHook();
                break;

            case GrappleState.Firing:
                hook.Translate(mouseDir.normalized * Time.deltaTime * hookSpeed);

                if (Vector2.Distance(transform.position, hook.position) > maxDistance)
                {
                    currentState = GrappleState.Returning;
                }                
                break;

            case GrappleState.Returning:
                hook.position = Vector2.MoveTowards(hook.position, transform.position, Time.deltaTime * hookSpeed);

                if (Vector2.Distance(transform.position, hook.position) < 0.1f)
                {
                    hook.gameObject.SetActive(false);
                    currentState = GrappleState.Idle;
                }
                break;

            case GrappleState.Hooked:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    if (hookedEnemy != null || hookedBoss != null)
                    {
                        anim.SetTrigger("Attack");
                        anim.speed = 2.0f;
                    }
                    joint.distance = 0.5f;
                    currentState = GrappleState.Retracting;
                }

                if (Input.GetMouseButtonUp(0))
                {
                    CancelHook();
                    currentState = GrappleState.Idle;
                }
                break;

            case GrappleState.Retracting:
                float prevDistance = joint.distance;
                joint.distance = Mathf.MoveTowards(joint.distance, 0.5f, Time.deltaTime * 5f);
                //무적
                
                // 줄이 줄어들었고 아직 데미지 안 줬으면
                if (!hasDamagedEnemy && joint.distance <= prevDistance)
                {
                    if (hookedEnemy != null)
                    {                        
                        hookedEnemy.TakeDamage(100);
                        hasDamagedEnemy = true;
                        Debug.Log("적에게 데미지 입힘!");
                    }
                    if (hookedBoss != null)
                    {
                        hookedBoss.TakeDamage(100);
                        hasDamagedEnemy = true;
                        Debug.Log("보스에게 데미지 입힘!");
                    }

                }

                if (joint.distance <= 0.5f)
                {                    
                    currentState = GrappleState.Hooked;
                }
                SoundManager.Instance.PlaySFX(3);
                break;
        }
    }

    void FireHook()
    {
        mouseDir = (Vector2)(Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        hook.position = transform.position;
        hook.gameObject.SetActive(true);
        hookRb.bodyType = RigidbodyType2D.Dynamic;
        currentState = GrappleState.Firing;
        SoundManager.Instance.PlaySFX(2);
    }

    public void ConnectHook(Vector2 contactPoint, GameObject target)
    {
        if (target.CompareTag("Boss"))
        {
            Debug.Log("보스에 훅이 닿음! 튕겨냅니다.");
            currentState = GrappleState.Returning;
            return;
        }
        joint.connectedBody = GetComponent<Rigidbody2D>();
        joint.enabled = true;
        joint.distance = Vector2.Distance(transform.position, contactPoint);

        hookRb.velocity = Vector2.zero;
        hookRb.angularVelocity = 0f;
        hookRb.bodyType = RigidbodyType2D.Static;

        if (target != null && target != hook.gameObject)
        {
            Debug.Log("훅에 닿은 오브젝트: " + target.name);
        }

        if (target.CompareTag("Enemy"))
        {
            hookedEnemy = target.GetComponent<EnemyHealth>();            
            hookedBoss = target.GetComponent<BossHealth>();

            if (hookedEnemy != null)
                Debug.Log($"hookedEnemy 설정됨: {hookedEnemy.name}");

            if (hookedBoss != null)
                Debug.Log($"hookedBoss 설정됨: {hookedBoss.name}");
        }
        else
        {
            hookedEnemy = null;
            hookedBoss = null;
            Debug.Log("hookedEnemy와 hookedBoss가 null임");
        }

        hasDamagedEnemy = false;
        currentState = GrappleState.Hooked;
    }

    void CancelHook()
    {
        joint.enabled = false;
        hook.gameObject.SetActive(false);
        hookRb.bodyType = RigidbodyType2D.Kinematic;

        hookedEnemy = null;
        hasDamagedEnemy = false;
    }

    public void ResetAnimSpeed()
    {
        anim.speed = 1.0f;
    }
}

