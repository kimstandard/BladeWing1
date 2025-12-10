using UnityEngine;
using UnityEngine.UI;

public class CameraZoom : MonoBehaviour
{
    public Transform target;         // 따라갈 대상 (플레이어)
    public float zoomSpeed = 2f;     // 줌 속도
    public float targetSize = 2f;    // 줌인될 사이즈

    public float fadeSpeed = 1f;     // 어두워지는 속도
    public float minY = 0f;          // 카메라 y 위치 최소값 (밑부분 고정)

    private Camera cam;
    private float originalSize;
    private bool isZooming = false;

    private Image fadePanel;
    private Color fadeColor;

    public Vector2 playerScreenPosition = new Vector2(0.5f, 0.2f);

    private void Start()
    {
        cam = Camera.main;
        originalSize = cam.orthographicSize;

        GameObject fadeObj = GameObject.Find("FadePanel");
        if (fadeObj != null)
        {
            fadePanel = fadeObj.GetComponent<Image>();
            fadeColor = fadePanel.color;
            fadeColor.a = 0;
            fadePanel.color = fadeColor;
        }
    }

    private void LateUpdate()
    {
        if (isZooming && cam != null && target != null)
        {
            // 플레이어 위치를 월드 좌표 -> 뷰포트 좌표 변환 (0~1)
            Vector3 viewportPos = cam.WorldToViewportPoint(target.position);

            // 플레이어가 viewport에서 원하는 위치에 있도록 카메라 위치 조정
            float diffY = viewportPos.y - playerScreenPosition.y;

            // 카메라 y 위치를 플레이어 y 위치에서 diffY * 카메라 높이만큼 빼서 맞춤
            float camY = cam.transform.position.y + diffY * cam.orthographicSize * 2f;

            // 카메라 위치 업데이트 (x는 플레이어 x, y는 계산된 값)
            cam.transform.position = new Vector3(target.position.x, camY, cam.transform.position.z);

            // 줌 처리
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);

            if (fadePanel != null && fadeColor.a < 1f)
            {
                fadeColor.a += Time.deltaTime * fadeSpeed;
                fadeColor.a = Mathf.Clamp01(fadeColor.a);
                fadePanel.color = fadeColor;
            }
        }
    }

    public void StartZoom(Transform player)
    {
        target = player;
        isZooming = true;
    }
}
