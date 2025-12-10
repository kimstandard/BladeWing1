using UnityEngine;

public class Pillar : MonoBehaviour
{
    public float raiseHeight = 3f;          // 얼마나 올라갈지
    public float raiseSpeed = 1f;           // 얼마 속도로 올라갈지

    private Vector3 targetPosition;
    private bool shouldRaise = false;

    void Start()
    {
        targetPosition = transform.position + Vector3.up * raiseHeight;
    }

    void Update()
    {
        if (shouldRaise)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * raiseSpeed);
        }
    }

    public void StartRaising()
    {
        shouldRaise = true;
    }
}