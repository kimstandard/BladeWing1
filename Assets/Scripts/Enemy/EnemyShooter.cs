using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootInterval = 2f;
    public float bulletSpeed = 10f;
    public float detectionRange = 10f;

    private float shootTimer;
    private Transform target;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;

        shootTimer = shootInterval;
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (distance <= detectionRange)
        {
            shootTimer -= Time.deltaTime;

            // 스프라이트 방향 전환 (옵션)
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            if (sprite != null)
                sprite.flipX = target.position.x < transform.position.x;

            if (shootTimer <= 0f)
            {
                Shoot(); // ← 이제는 방향 인자 안 넘겨도 됨
                shootTimer = shootInterval;
            }
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null && target != null)
        {
            Vector2 direction = (target.position - firePoint.position).normalized;
            rb.velocity = direction * bulletSpeed;
        }
    }
}
