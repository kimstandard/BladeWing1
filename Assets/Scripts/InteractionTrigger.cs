using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    public GameObject uiTextObject; // UI 텍스트 오브젝트

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            uiTextObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            uiTextObject.SetActive(false);
        }
    }
}
