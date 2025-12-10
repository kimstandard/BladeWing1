using UnityEngine;

public interface ICheckpointSavable
{
    void SaveState();
    void LoadState();
    string GetUniqueKey(); // 적 고유 ID 등
}


public class CheckpointManager : MonoBehaviour
{
    public void SaveCheckpoint()
    {
        foreach (var savable in FindObjectsOfType<MonoBehaviour>())
        {
            if (savable is ICheckpointSavable checkpoint)
            {
                checkpoint.SaveState();
            }
        }

        PlayerPrefs.SetInt("HasSavedCheckpoint", 1);
        PlayerPrefs.Save();
    }

    public void LoadCheckpoint()
    {
        if (PlayerPrefs.GetInt("HasSavedCheckpoint", 0) == 0)
            return; // 저장된 체크포인트가 없음

        foreach (var savable in FindObjectsOfType<MonoBehaviour>())
        {
            if (savable is ICheckpointSavable checkpoint)
            {
                checkpoint.LoadState();
            }
        }
    }

    public void ResetCheckpoint()
    {
        PlayerPrefs.DeleteAll();
    }
}
