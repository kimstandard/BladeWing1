using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float parallaxFactor = 0.5f; // 카메라 이동에 반응하는 정도 (0~1)
    public float backgroundWidth = 20f; // 배경 1장의 가로 길이

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        // 카메라 이동량 계산
        Vector3 delta = cameraTransform.position - lastCameraPosition;

        // 배경 이동 (parallax 적용)
        transform.position += new Vector3(delta.x * parallaxFactor, 0f, 0f);
        lastCameraPosition = cameraTransform.position;

        // 무한 반복 처리 (카메라와 배경 거리 비교)
        float cameraX = cameraTransform.position.x;
        float backgroundX = transform.position.x;

        if (cameraX - backgroundX >= backgroundWidth)
        {
            transform.position += new Vector3(backgroundWidth * 2f, 0f, 0f);
        }
    }
}
