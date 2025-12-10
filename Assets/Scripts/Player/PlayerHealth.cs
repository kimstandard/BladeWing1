using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100;
    public float currentHealth;
    public bool amIplayer = true;

    public Slider healthSlider;
    public bool isDead = false;

    [Header("무적 관련")]
    public float invincibleTime = 1.5f;       // 무적 지속 시간
    private bool isInvincible = false;
    
    private SpriteRenderer spriteRenderer;     // 깜빡임에 사용할 SpriteRenderer
    Animator anim;

    void Start()
    {
        currentHealth = maxHealth;        
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);        

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityCoroutine());
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);        
    }

    void Die()
    {
        if (!amIplayer)
        {
            BossLineConnector bossLineConnector = GetComponent<BossLineConnector>();
            bossLineConnector.OnDestroy();
            Destroy(gameObject);
        }
        else
        {
            isDead = true;
            Debug.Log("플레이어 사망!");
            anim.SetTrigger("Die");
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                MoveCamera moveCam = mainCam.GetComponent<MoveCamera>();
                if (moveCam != null)
                    moveCam.enabled = false;
            }
            FindObjectOfType<CameraZoom>()?.StartZoom(transform);
            Invoke(nameof(ReloadAfterDeath), 2.5f);
        }
    }

    void ReloadAfterDeath()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 무적 시간 + 깜빡임 코루틴
    IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        float elapsed = 0f;
        bool isVisible = true;

        while (elapsed < invincibleTime)
        {
            isVisible = !isVisible;
            if (spriteRenderer != null)
                spriteRenderer.enabled = isVisible;

            yield return new WaitForSeconds(0.1f); // 깜빡임 간격
            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true; // 다시 보이도록 설정

        isInvincible = false;
    }
}
