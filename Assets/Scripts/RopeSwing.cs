using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RopeSwing : MonoBehaviour
{
    public LineRenderer lineRenderer;     // 줄 시각화
    public LayerMask grappleLayer;        // 걸 수 있는 레이어
    public float maxDistance = 10f;       // 최대 거리
    public float swingForce = 10f;        // 좌우 흔들기 힘

    private DistanceJoint2D joint;        // 줄 조인트
    private Vector2 grapplePoint;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.enabled = false;
        joint.autoConfigureDistance = false;
        joint.enableCollision = true;

        rb.gravityScale = 1f;
        rb.mass = 1f;

        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
    }

    void Update()
    {
        // 마우스로 줄 걸기
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePos - (Vector2)transform.position;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, maxDistance, grappleLayer);

            if (hit.collider != null)
            {
                grapplePoint = hit.point;
                joint.connectedAnchor = grapplePoint;
                joint.distance = Vector2.Distance(transform.position, grapplePoint) * 0.9f; // 약간 짧게 설정
                joint.enabled = true;
                lineRenderer.enabled = true;
            }
        }

        // 마우스 떼면 줄 해제
        if (Input.GetMouseButtonUp(0))
        {
            joint.enabled = false;
            lineRenderer.enabled = false;
        }

        // 줄 시각화
        if (joint.enabled)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, grapplePoint);

            // 좌우 입력으로 힘 가하기
            float horizontal = Input.GetAxisRaw("Horizontal"); // A/D 또는 ←/→
            Vector2 force = new Vector2(horizontal * swingForce, 0);
            rb.AddForce(force, ForceMode2D.Force);
        }
    }
}
