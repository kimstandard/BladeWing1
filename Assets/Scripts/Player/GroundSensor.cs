using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    private PlayerController player;

    private void Awake()
    {
        GetReferences();
        //InitFields();
    }

    private void GetReferences()
    {
        player = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Ground")
        {
            player.SetIsGrounded(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Ground")
        {
            player.SetIsGrounded(false);
        }
    }
}