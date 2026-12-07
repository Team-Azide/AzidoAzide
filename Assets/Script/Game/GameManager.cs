using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private DialogueUI dialogueUI;

    public bool IsInDialogue => dialogueUI.IsInDialogue;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool TryStartDialogue(DialogueData dialogueData)
    {
        return dialogueUI.ShowDialogueUI(dialogueData);
    }

    public void AdvanceDialogue()
    {
        dialogueUI.NextDialogueUI();
    }
}
