using UnityEngine;

public class SpellAttack : MonoBehaviour
{
    public float damage = 20f;
    public LayerMask playerLayer;

    private BoxCollider2D boxCollider;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            Debug.LogWarning("BoxCollider2D가 없습니다! 폭발 범위를 계산할 수 없습니다.");
        }
    }

    void ApplyDamageToPlayers()
    {
        if (boxCollider == null) return;

        Vector2 center = (Vector2)transform.position + boxCollider.offset * transform.localScale;
        Vector2 size = boxCollider.size * transform.localScale;

        // 레이어 마스크로 필터링된 플레이어들만 감지
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, playerLayer);

        foreach (Collider2D hit in hits)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log("플레이어에게 데미지 입힘!");
            }
        }
    }

    void Destruct()
    {
        Destroy(gameObject); // 이펙트가 잠깐 보이도록 약간의 딜레이 후 파괴
    }

    void OnDrawGizmosSelected()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.color = Color.red;
            Vector2 center = (Vector2)transform.position + col.offset * transform.localScale;
            Vector2 size = col.size * transform.localScale;
            Gizmos.DrawWireCube(center, size);
        }
    }
}
