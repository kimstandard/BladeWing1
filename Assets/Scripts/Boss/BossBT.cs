using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class BossBT : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;

    private BossHealth bossHealth;
    private bool isDead = false;

    [Header("Teleport")]
    public float teleportTriggerDistance = 6f; // 이 거리 이상이면 순간이동 고려
    public float teleportRange = 2f;
    public float teleportCooldown = 5f;    

    [Header("Ranged Attack")]
    public float meleeDamage = 20f;
    public GameObject rangedAttackPrefab;
    public float rangedAttackCooldown = 4f;
    public int rangedAttackCount = 3; // 원거리 공격 횟수
    private bool isRangedAttacking = false;
    private float lastRangedAttackTime = -Mathf.Infinity;


    [Header("Melee Attack")]
    public float attackRange = 2f;
    public Vector2 meleeBoxSize = new Vector2(1.5f, 1f); // 히트박스 크기
    public Vector2 meleeBoxOffset = new Vector2(1f, 0f);
    public Transform meleeAttackPoint;
    public LayerMask playerLayer;

    private float lastTeleportTime = -Mathf.Infinity;
    private Animator animator;
    private BTNode root;

    private bool isAttacking = false;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossHealth = GetComponent<BossHealth>();        
        bossHealth.OnBossDied += HandleBossDied;
        

        // 조건 노드
        var playerIsClose = new ConditionNode(() =>
            Vector2.Distance(transform.position, player.position) <= attackRange);

        var playerIsFar = new ConditionNode(() =>
            Vector2.Distance(transform.position, player.position) > teleportTriggerDistance);

        var canTeleport = new ConditionNode(() =>
            Time.time >= lastTeleportTime + teleportCooldown);

        var playerIsOutsideAttackRange = new ConditionNode(() =>
            Vector2.Distance(transform.position, player.position) > attackRange);

        var bossIsDead = new ConditionNode(() => isDead);        

        // 액션 노드
        var teleport = new ActionNode(TeleportToPlayer);
        var meleeAttack = new ActionNode(MeleeAttack);
        var moveToPlayer = new ActionNode(MoveToPlayer);
        var handleDeath = new ActionNode(DieAction);
        var rangeAttack = new ActionNode(RangedAttack);

        // 트리 구성
        root = new Selector(new List<BTNode>
        {
            // 1. 죽음 처리
            new Sequence(new List<BTNode> {
                bossIsDead,
                handleDeath
            }),

            // 2. 원거리 공격: 너무 멀고 쿨타임 OK
            new Sequence(new List<BTNode> {
                new ConditionNode(() =>
                    !isAttacking &&
                    Vector2.Distance(transform.position, player.position) > attackRange &&
                    Time.time >= lastRangedAttackTime + rangedAttackCooldown),
                rangeAttack
            }),

            // 3. 순간이동 공격: 멀고 쿨 OK
            new Sequence(new List<BTNode> {
                new ConditionNode(() =>
                    !isAttacking &&
                    Vector2.Distance(transform.position, player.position) > teleportTriggerDistance),
                canTeleport,
                teleport
            }),

            // 4. 걷기 이동 (텔레포트 거리보다 멀거나 텔레포트 불가능할 때)
            new Sequence(new List<BTNode> {
                new ConditionNode(() =>
                    !isAttacking &&
                    Vector2.Distance(transform.position, player.position) > attackRange),
                moveToPlayer
            }),

            // 5. 근접 공격
            new Sequence(new List<BTNode> {
                playerIsClose,
                meleeAttack
            })
        });


    }

    void Update()
    {
        FacePlayer();
        root.Evaluate();
    }

    NodeState TeleportToPlayer()
    {
        animator.SetBool("isWalking", false); // 이동 중단
        animator.SetTrigger("Teleport");
        lastTeleportTime = Time.time;
        Debug.Log("순간이동!");
        return NodeState.Success;
    }

    NodeState MeleeAttack()
    {
        animator.SetBool("isWalking", false);
        if (!isAttacking)
        {
            isAttacking = true;
            animator.SetTrigger("MeleeAttack");            
            Debug.Log("근접 공격 시작!");
        }


        return NodeState.Running;
    }

    NodeState MoveToPlayer()
    {

        float distance = Vector2.Distance(transform.position, player.position);
        if (isAttacking != false)
        {
            animator.SetBool("isWalking", false);  // 멈춤
            return NodeState.Failure;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

        animator.SetBool("isWalking", true);  // 걷는 애니메이션 실행
        Debug.Log("플레이어에게 이동 중");
        return NodeState.Running;
    }

    NodeState RangedAttack()
    {
        animator.SetBool("isWalking", false);
        if (!isAttacking)
        {
            isAttacking = true;
            isRangedAttacking = true;
            lastRangedAttackTime = Time.time;
            StartCoroutine(RangedAttackMultiple());
            Debug.Log("원거리 공격 시작!");
        }

        // 공격 중이면 Running 상태 반환
        return isAttacking ? NodeState.Running : NodeState.Success;
    }    

    private IEnumerator RangedAttackMultiple()
    {
        for (int i = 0; i < rangedAttackCount; i++)
        {
            animator.SetTrigger("RangedAttack");
            isAttacking = true;
            isRangedAttacking = true;
            yield return new WaitForSeconds(1f); // 애니메이션 딜레이에 맞게 조절
        }
        
        Debug.Log("원거리 공격 종료");
    }

    NodeState DieAction()
    {
        // 이미 처리한 경우에도 계속 호출되지 않도록
        animator.SetBool("isWalking", false);
        animator.SetTrigger("Die");
        Debug.Log("행동트리: 보스 사망 노드 실행");

        return NodeState.Success;
    }

    // 애니메이션 이벤트에서 호출
    public void PerformTeleport()
    {
        Vector2 dir = (transform.position - player.position).normalized;
        Vector2 targetPos = (Vector2)player.position + dir * teleportRange;
        transform.position = targetPos;
    }

    public void OnMeleeAttackEnd()
    {
        isAttacking = false;
        Debug.Log("공격 종료");
    }

    void FacePlayer()
    {
        if (!isAttacking)
        {
            spriteRenderer.flipX = player.position.x > transform.position.x;
        }
    }

    public void PerformRangedAttack()
    {
        Vector2 spawnPos = player.position + Vector3.up * 1.5f;
        Instantiate(rangedAttackPrefab, spawnPos, Quaternion.identity);
        Debug.Log("플레이어 위치에 원거리 공격 프리팹 생성!");
    }

    void PerformMeleeHit()
    {
        // 보스가 바라보는 방향에 따라 offset 반전
        Vector2 offset = spriteRenderer.flipX ? new Vector2(-meleeBoxOffset.x, meleeBoxOffset.y) : meleeBoxOffset;
        Vector2 attackCenter = (Vector2)transform.position + offset;

        Collider2D[] hits = Physics2D.OverlapBoxAll(attackCenter, meleeBoxSize, 0f, playerLayer);
        foreach (var hit in hits)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(meleeDamage);
                Debug.Log("근접 공격으로 플레이어에게 데미지!");
            }
        }
    }

    private void HandleBossDied()
    {
        isDead = true;
        Debug.Log("BossBT: 보스가 죽었습니다. isDead = true");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Vector2 editorOffset = meleeBoxOffset;
            Vector2 center = (Vector2)transform.position + editorOffset;
            Gizmos.DrawWireCube(center, meleeBoxSize);
        }
        else
#endif
        {
            Vector2 offset = spriteRenderer != null && spriteRenderer.flipX ? new Vector2(-meleeBoxOffset.x, meleeBoxOffset.y) : meleeBoxOffset;
            Vector2 center = (Vector2)transform.position + offset;
            Gizmos.DrawWireCube(center, meleeBoxSize);
        }
    }
}
