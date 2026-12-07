using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject focusPrompt;
    [SerializeField] private NPCData npcData;

    [SerializeField] private DialogueData testDialogueData;

    public void OnFocusEnter()
    {
        if (focusPrompt != null)
            focusPrompt.SetActive(true);
    }

    public void OnFocusExit()
    {
        if (focusPrompt != null)
            focusPrompt.SetActive(false);
    }

    public void Interact()
    {
        GameManager.Instance.TryStartDialogue(testDialogueData);
    }
}
