using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public Button continueButton;
    public Button newGameButton;

    private void Start()
    {
        // 저장된 씬 정보가 있는지 확인
        if (PlayerPrefs.HasKey("SavedScene"))
        {
            continueButton.interactable = true;
        }
        else
        {
            continueButton.interactable = false;
        }
    }

    // 이어하기 버튼 - 저장된 씬으로 이동
    public void OnContinueClicked()
    {
        if (PlayerPrefs.HasKey("SavedScene"))
        {
            string sceneToLoad = PlayerPrefs.GetString("SavedScene");
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    // 새로하기 버튼 - 저장 데이터 삭제 후 처음 씬으로 이동
    public void OnNewGameClicked()
    {
        PlayerPrefs.DeleteAll(); // 위치, 적 상태 등 모두 초기화
        PlayerPrefs.Save();

        SceneManager.LoadScene("Tutorial"); // 첫 씬 이름으로 교체
    }
}
