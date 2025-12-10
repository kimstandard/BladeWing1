using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool hasSaved = false; // 이미 저장했는지 여부

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasSaved) return; // 이미 저장했으면 무시

        if (other.CompareTag("Player"))
        {
            hasSaved = true; // 저장 플래그 설정

            other.GetComponent<PlayerPositionSaver>()?.SavePosition();

            var savables = FindObjectsOfType<MonoBehaviour>(true); // true: 비활성 오브젝트도 포함
            foreach (var savable in savables)
            {
                if (savable is ICheckpointSavable checkpointSavable)
                {
                    checkpointSavable.SaveState();
                }
            }

            Debug.Log("체크포인트 저장됨!");
        }
    }
}
