using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;

    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image speakerPortrait;

    private IReadOnlyList<Dialogue> nowDialogue;
    private int dialogueIndex;

    public bool IsInDialogue => nowDialogue != null;

    void Awake()
    {
        HideDialogueUI();
    }

    public bool ShowDialogueUI(DialogueData dialogueData)
    {
        if (IsInDialogue)
            return false;

        var dialogues = dialogueData.Dialogues;
        if (dialogues == null || dialogues.Count == 0)
            return false;

        nowDialogue = dialogues;
        dialogueIndex = 0;

        ShowLine(nowDialogue[dialogueIndex]);
        dialoguePanel.SetActive(true);

        return true;
    }

    public void NextDialogueUI()
    {
        if (!IsInDialogue)
            return;

        dialogueIndex++;
        if (dialogueIndex >= nowDialogue.Count)
        {
            HideDialogueUI();
            return;
        }

        ShowLine(nowDialogue[dialogueIndex]);
    }

    private void ShowLine(Dialogue line)
    {
        speakerNameText.text = line.SpeakerName;
        dialogueText.text = line.DialogueText;
        if (line.SpeakerPortrait == null)
        {
            speakerPortrait.sprite = null;
            speakerPortrait.color = Color.clear;
        }
        else
        {
            speakerPortrait.sprite = line.SpeakerPortrait;
            speakerPortrait.color = Color.white;
        }
    }

    private void HideDialogueUI()
    {
        nowDialogue = null;
        dialoguePanel.SetActive(false);
    }
}
