using UnityEngine;

public class PlayerDialogueTrigger : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public DialogueLoader loader;

    private void OnTriggerEnter2D(Collider2D other)
    {
        DialogueTrigger trigger = other.GetComponent<DialogueTrigger>();
        if (trigger != null && trigger.CanTalk())
        {
            string fileName = trigger.GetFileName();
            DialogueData data = loader.LoadDialogue(fileName);
            dialogueManager.SetPortrait(trigger.GetDialogueImage());
            dialogueManager.StartDialogue(data);
            trigger.MarkAsTalked(); // 대화 시작 후 "한 번만" 표시
        }
    }
}