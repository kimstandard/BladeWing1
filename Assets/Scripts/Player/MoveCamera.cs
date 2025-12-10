using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform target;
    public float speed = 3;

    public Vector2 center;
    public Vector2 size;
    float height;
    float width;

    private Vector3 shakeOffset = Vector3.zero;  // 흔들림 오프셋

    void Start()
    {
        height = Camera.main.orthographicSize;
        width = height * Screen.width / Screen.height;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }

    void LateUpdate()
    {
        // 기본 위치는 타겟 기준으로 따라감
        Vector3 desiredPosition = Vector3.Lerp(transform.position, target.position, Time.deltaTime * speed);

        // 흔들림 오프셋 적용
        desiredPosition += shakeOffset;

        float lx = size.x * 0.5f - width;
        float clampX = Mathf.Clamp(desiredPosition.x, -lx + center.x, lx + center.x);

        float ly = size.y * 0.5f - height;
        float clampY = Mathf.Clamp(desiredPosition.y, -ly + center.y, ly + center.y);

        transform.position = new Vector3(clampX, clampY, -10f);
    }

    // 외부에서 흔들림을 적용하는 함수
    public void SetShakeOffset(Vector3 offset)
    {
        shakeOffset = offset;
    }
}