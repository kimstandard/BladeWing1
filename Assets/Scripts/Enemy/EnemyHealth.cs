using UnityEngine;
using System;

public class EnemyHealth : MonoBehaviour, ICheckpointSavable
{
    public int health = 100;
    private EnemyFSM fsm;
    public Action onDeath;
    private bool isDead = false;

    private void Awake()
    {
        fsm = GetComponent<EnemyFSM>();
        if (fsm == null)
            fsm = GetComponentInParent<EnemyFSM>();
    }

    private void Start()
    {
        LoadState(); // 시작할 때 저장된 상태 불러오기
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;

        if (health <= 0 && !fsm.IsDead)
        {
            isDead = true;

            onDeath?.Invoke();
            fsm.Die(); // FSM에게 죽음 알림

            SaveState(); // 죽었으면 상태 저장
        }
    }

    // 고유 키 반환 (씬 이름 + 오브젝트 이름으로)
    public string GetUniqueKey()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        return $"Enemy_{sceneName}_{gameObject.name}_{transform.position}";
    }

    public void SaveState()
    {
        PlayerPrefs.SetInt(GetUniqueKey(), isDead ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadState()
    {
        int saved = PlayerPrefs.GetInt(GetUniqueKey(), 0);
        isDead = saved == 1;

        if (isDead)
        {
            gameObject.SetActive(false); // 이미 죽은 적이면 비활성화
            // 필요하다면 fsm 상태도 직접 죽음으로 처리 가능
            if (fsm != null)
                fsm.Die(); // 상태 일치 보장
        }
    }
}
