using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private readonly List<Collider2D> interactionCollidersInRange = new();
    private IInteractable focusedInteractionTarget;
    private bool isPromptSuppressed;

    public void Interact()
    {
        if (!isActiveAndEnabled)
            return;

        UpdateFocus();
        focusedInteractionTarget?.Interact();
    }

    public void SetPromptSuppressed(bool suppressed)
    {
        if (isPromptSuppressed == suppressed)
            return;

        isPromptSuppressed = suppressed;
        if (suppressed)
            focusedInteractionTarget?.OnFocusExit();
        else
            UpdateFocus(refreshPrompt: true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || !other.TryGetComponent<IInteractable>(out _))
            return;

        interactionCollidersInRange.Add(other);
        UpdateFocus();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (interactionCollidersInRange.Remove(other))
            UpdateFocus();
    }

    void OnDisable()
    {
        interactionCollidersInRange.Clear();
        UpdateFocus();
    }

    private void UpdateFocus(bool refreshPrompt = false)
    {
        IInteractable nextTarget = null;
        foreach (Collider2D collider in interactionCollidersInRange)
        {
            if (collider == null || !collider.isActiveAndEnabled || !collider.TryGetComponent(out IInteractable interactionTarget))
                continue;

            if (interactionTarget == focusedInteractionTarget)
            {
                if (refreshPrompt)
                    interactionTarget.OnFocusEnter();

                return;
            }

            nextTarget ??= interactionTarget;
        }

        if (focusedInteractionTarget == nextTarget)
            return;

        IInteractable previousTarget = focusedInteractionTarget;
        focusedInteractionTarget = nextTarget;

        if (!isPromptSuppressed)
        {
            if (previousTarget is Object previousObject && previousObject != null)
                previousTarget.OnFocusExit();

            focusedInteractionTarget?.OnFocusEnter();
        }
    }
}
