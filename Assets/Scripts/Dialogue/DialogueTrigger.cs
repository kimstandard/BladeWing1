using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public string jsonFileName;
    public bool onlyOnce = true; // true: 1회만 대화, false: 계속 대화 가능
    private bool hasTalked = false;
    public Sprite dialogueImage;

    public bool CanTalk()
    {
        return !hasTalked || !onlyOnce;
    }

    public void MarkAsTalked()
    {
        if (onlyOnce)
            hasTalked = true;
    }

    public string GetFileName()
    {
        return jsonFileName;
    }

    public Sprite GetDialogueImage()
    {
        return dialogueImage;
    }
}
