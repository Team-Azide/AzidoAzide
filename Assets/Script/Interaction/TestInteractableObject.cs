using UnityEngine;

public class TestInteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject focusPrompt;

    public void OnFocusEnter()
    {
        Debug.Log(gameObject.name + " FocusEnter");
        if (focusPrompt != null)
            focusPrompt.SetActive(true);
    }

    public void OnFocusExit()
    {
        Debug.Log(gameObject.name + " FocusExit");
        if (focusPrompt != null)
            focusPrompt.SetActive(false);
    }

    public void Interact()
    {
        Debug.Log(gameObject.name + " Interact");
    }
}
