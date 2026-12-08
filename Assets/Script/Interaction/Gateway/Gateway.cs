using UnityEngine;

public class Gateway : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject focusPrompt;

    [SerializeField] private string targetSceneName;
    [SerializeField] private string targetSpawnId;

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
        GameManager.Instance.ChangeScene(targetSceneName, targetSpawnId);
    }
}
