using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 destination;

    // prefab화를 통해 사용하기 위함.
    [SerializeField] private float speed;
    [SerializeField] private Vector2 start_pos, end_pos;

    private void Awake()
    {
        GetReferences();
        InitFields();
    }

    private void GetReferences()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void InitFields()
    {
        destination = end_pos;
    }

    private void Start()
    {
        transform.position = start_pos;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        transform.Translate((destination - (Vector2)transform.position).normalized * speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, destination) <= 0.125f)
        {
            if (destination == start_pos) { destination = end_pos; }
            else { destination = start_pos; }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<GroundSensor>())
        {
            other.transform.parent.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<GroundSensor>())
        {
            other.transform.parent.transform.SetParent(null);
        }
    }
}