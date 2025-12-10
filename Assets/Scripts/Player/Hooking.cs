using UnityEngine;

public class Hooking : MonoBehaviour
{
    private Grappling grappling;
     
    void Start()
    {
        grappling = GameObject.Find("Player").GetComponent<Grappling>();
    }


    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.CompareTag("canHook") || collision.CompareTag("Enemy") || collision.CompareTag("Boss"))
        {
            grappling.ConnectHook(transform.position, collision.gameObject);
        }
    }
}
