using UnityEngine;

public class ActiveObjects : MonoBehaviour
{
    public GameObject[] targetObjects; // 활성화할 오브젝트 배열
    private bool hasTalked = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTalked) // 플레이어가 닿았을 때
        {
            foreach (GameObject obj in targetObjects)
            {
                if (obj != null)
                {
                    obj.SetActive(true);
                }
            }
            hasTalked = true;
        }
    }
}
