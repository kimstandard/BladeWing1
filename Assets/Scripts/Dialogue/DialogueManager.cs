using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI sentenceText;
    public Image portraitImage;
    public GameObject panel;

    private Queue<DialogueLine> lines;
    private bool isTyping = false;

    public static DialogueManager Instance;
    public bool IsDialogueActive { get; private set; } = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        lines = new Queue<DialogueLine>();
        panel.SetActive(false);
        if (portraitImage != null)
            portraitImage.enabled = false;
    }

    void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(KeyCode.Space) && !isTyping)
        {
            ShowNextLine();
        }
    }

    public void StartDialogue(DialogueData data)
    {
        IsDialogueActive = true;
        panel.SetActive(true);
        lines.Clear();
        foreach (var line in data.dialogues)
            lines.Enqueue(line);

        ShowNextLine();
    }

    public void ShowNextLine()
    {
        if (isTyping) return;

        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }

        var line = lines.Dequeue();
        speakerText.text = line.speaker;
        StopAllCoroutines();
        StartCoroutine(TypeSentence(line.sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        sentenceText.text = "";
        foreach (char c in sentence)
        {
            sentenceText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        IsDialogueActive = false;
        panel.SetActive(false);
        if (portraitImage != null)
            portraitImage.enabled = false;
    }

    public void SetPortrait(Sprite sprite)
    {
        if (portraitImage == null) return;

        if (sprite != null)
        {
            portraitImage.sprite = sprite;
            portraitImage.enabled = true;
        }
        else
        {
            portraitImage.enabled = false;
        }
    }
}