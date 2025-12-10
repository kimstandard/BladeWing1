using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BossLineConnector : MonoBehaviour
{    
    public GameObject boss; // GameObject로 변경
    private LineRenderer lineRenderer;

    [Header("Line Options")]
    public float startWidth = 0.05f;
    public float endWidth = 0.05f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
        boss = GameObject.FindWithTag("Boss");
    }

    void Update()
    {
        if (boss != null)
        {
            // 라인을 자신의 위치와 보스 위치로 설정
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, boss.transform.position);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        boss = newTarget;
        lineRenderer.enabled = (boss != null);
    }

    public void OnDestroy()
    {
        if (boss != null)
        {
            boss.tag = "Enemy"; // 보스 태그 변경
            Debug.Log("보스 태그가 Enemy로 변경됨!");
        }
    }
}

