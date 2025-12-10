using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public interface IEnemyState
{
    void EnterState(EnemyFSM enemy);
    void UpdateState(EnemyFSM enemy);
    void ExitState(EnemyFSM enemy);
}


public class EnemyFSM : MonoBehaviour
{
    private IEnemyState currentState;

    [Header("Settings")]
    public Transform player;
    public float detectRange = 10f;
    public float attackRange = 8f;
    public float speed = 3f;
    public bool IsDead = false;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    [Header("Components")]
    public Animator animator;

    [Header("Ground Check")]
    public Transform groundCheck; // 발밑 기준점 (Transform을 에디터에서 할당해야 함)
    public float groundCheckDistance = 1f;
    public LayerMask groundLayer; // 바닥으로 인식할 레이어

    private void Start()
    {
        GameObject foundPlayer = GameObject.FindWithTag("Player");
        player = foundPlayer.transform;
        animator = GetComponent<Animator>();
        ChangeState(new IdleState());
    }

    private void Update()
    {
        currentState?.UpdateState(this);
    }


    public void ChangeState(IEnemyState newState)
    {
        currentState?.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    // 유틸리티 메서드들

    public void SetAnimation(string animName)
    {
        animator?.Play(animName);
    }

    public void SetBool(string paramName, bool value)
{
    if (animator != null)
        animator.SetBool(paramName, value);
}

    public bool IsGroundAhead()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    public bool IsPlayerInRange()
    {
        return Vector2.Distance(transform.position, player.position) <= detectRange;
    }

    public bool IsPlayerInAttackRange()
    {
        return Vector2.Distance(transform.position, player.position) <= attackRange;
    }

    public void MoveTowardsPlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        transform.Translate(dir * Time.deltaTime * speed); // speed = 2
    }

    public void AttackPlayer()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null && player != null)
        {
            Vector2 direction = (player.position - firePoint.position).normalized;
            rb.velocity = direction * bulletSpeed;
        }
    }

    public void Die()
    {
        IsDead = true;
        ChangeState(new DieState());
    }

    public void DisableEnemy()
    {
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject);
    }

    public void LookAtPlayer()
    {
        if (player == null) return;

        Vector3 scale = transform.localScale;
        scale.x = player.position.x < transform.position.x ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

}

public class IdleState : IEnemyState
{
    private float timer = 0f;
    private float idleDuration = 2f;

    public void EnterState(EnemyFSM enemy)
    {
        timer = 0f;
        //enemy.SetAnimation("Idle");
        enemy.SetBool("isWalking", false);
    }

    public void UpdateState(EnemyFSM enemy)
    {
        timer += Time.deltaTime;

        // 공격 범위 안에 들어왔으면 공격 시작
        if (enemy.IsPlayerInAttackRange())
        {
            enemy.ChangeState(new AttackState());
            return;
        }

        // 추적 범위 안에 있고 바닥도 있으면 추적 시작
        if (enemy.IsPlayerInRange() && enemy.IsGroundAhead())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }
    }

    public void ExitState(EnemyFSM enemy) { }
}

public class ChaseState : IEnemyState
{
    public void EnterState(EnemyFSM enemy)
    {
        enemy.SetBool("isWalking", true);
    }

    public void UpdateState(EnemyFSM enemy)
    {
        // 바닥이 없으면 멈춤
        if (!enemy.IsGroundAhead())
        {
            enemy.ChangeState(new IdleState());
            return;
        }

        // 플레이어가 범위 벗어남 → Idle 상태로 전환
        if (!enemy.IsPlayerInRange())
        {
            enemy.ChangeState(new IdleState());
            return;
        }

        enemy.LookAtPlayer();
        enemy.MoveTowardsPlayer();

        // 공격 범위에 들어오면 → 공격 상태로 전환
        if (enemy.IsPlayerInAttackRange())
        {
            enemy.ChangeState(new AttackState());
        }
    }

    public void ExitState(EnemyFSM enemy) 
    { enemy.SetBool("isWalking", false); }
}

public class AttackState : IEnemyState
{
    private float attackCooldown = 1f;
    private float lastAttackTime;
    private bool hasAttacked = false;

    public void EnterState(EnemyFSM enemy)
    {
        lastAttackTime = Time.time;
        hasAttacked = false;
        enemy.animator.SetTrigger("isAttack");
        enemy.SetBool("isWalking", false);
    }

    public void UpdateState(EnemyFSM enemy)
    {
        if (enemy.IsDead)
        {
            enemy.ChangeState(new DieState());
            return;
        }

        //  바닥 체크는 여기서 하지 않음
        //  공격 범위를 벗어나면 다시 추격
        if (!enemy.IsPlayerInAttackRange())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            enemy.animator.SetTrigger("isAttack");
            lastAttackTime = Time.time;
            hasAttacked = false; // 다음 발사를 허용
        }
    }

    public void ExitState(EnemyFSM enemy) { }
}

public class DieState : IEnemyState
{
    public void EnterState(EnemyFSM enemy)
    {
        enemy.SetBool("isWalking", false);
        enemy.SetAnimation("Die");
        //enemy.DisableEnemy();
        //Debug.Log("State: Die");
    }

    public void UpdateState(EnemyFSM enemy) { }

    public void ExitState(EnemyFSM enemy) { }
}