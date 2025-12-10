using UnityEngine;
using System.Collections.Generic;

public class DialogueLoader : MonoBehaviour
{
    public DialogueData LoadDialogue(string fileName)
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(fileName);
        return JsonUtility.FromJson<DialogueData>(jsonFile.text);
    }
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    public string sentence;
}

[System.Serializable]
public class DialogueData
{
    public List<DialogueLine> dialogues;
}
