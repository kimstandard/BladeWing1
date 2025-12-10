using UnityEngine;
using System;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public GameObject bossShield;

    [Header("BossShield")]
    public Vector2 dropBoxCenter = Vector2.zero;
    public Vector2 dropBoxSize = new Vector2(4f, 2f); // width, height

    public float currentHealth;

    public event Action OnBossDied;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        gameObject.tag = "Boss";

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;

            OnBossDied?.Invoke();
        }
        else
        {
            //  콜라이더처럼 중심 기준으로 영역에서 랜덤 위치 구하기
            Vector2 boxMin = dropBoxCenter - dropBoxSize * 0.5f;
            Vector2 boxMax = dropBoxCenter + dropBoxSize * 0.5f;

            Vector2 randomLocalPos = new Vector2(
                UnityEngine.Random.Range(boxMin.x, boxMax.x),
                UnityEngine.Random.Range(boxMin.y, boxMax.y)
            );

            Vector3 spawnPos = transform.position + (Vector3)randomLocalPos;

            Instantiate(bossShield, spawnPos, Quaternion.identity);
        }   
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f); // 반투명 주황색
        Gizmos.DrawCube(transform.position + (Vector3)dropBoxCenter, new Vector3(dropBoxSize.x, dropBoxSize.y, 0.1f));

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + (Vector3)dropBoxCenter, new Vector3(dropBoxSize.x, dropBoxSize.y, 0.1f));
    }
}
