using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPositionSaver : MonoBehaviour
{
    private void Start()
    {        
        LoadPosition();
        SceneSaver.SaveCurrentScene(); // 여전히 사용 가능
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("모든 저장 데이터 삭제됨 (M 키 입력)");
        }
    }

    public void SavePosition()
    {
        Vector3 pos = transform.position;
        string scene = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetFloat($"{scene}_PlayerPosX", pos.x);
        PlayerPrefs.SetFloat($"{scene}_PlayerPosY", pos.y);
        PlayerPrefs.SetFloat($"{scene}_PlayerPosZ", pos.z);
        PlayerPrefs.Save();
    }

    public void LoadPosition()
    {
        string scene = SceneManager.GetActiveScene().name;

        if (PlayerPrefs.HasKey($"{scene}_PlayerPosX"))
        {
            float x = PlayerPrefs.GetFloat($"{scene}_PlayerPosX");
            float y = PlayerPrefs.GetFloat($"{scene}_PlayerPosY");
            float z = PlayerPrefs.GetFloat($"{scene}_PlayerPosZ");

            transform.position = new Vector3(x, y, z);
        }
    }

    public void ResetSavedPosition()
    {
        string scene = SceneManager.GetActiveScene().name;

        PlayerPrefs.DeleteKey($"{scene}_PlayerPosX");
        PlayerPrefs.DeleteKey($"{scene}_PlayerPosY");
        PlayerPrefs.DeleteKey($"{scene}_PlayerPosZ");
    }
}
