using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerInteraction == null)
            playerInteraction = GetComponent<PlayerInteraction>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovement.SetMoveInput(context.ReadValue<float>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerMovement.RequestJump();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerMovement.RequestDash();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerMovement.ToggleRun();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && !playerMovement.IsDashing)
        {
            if (GameManager.Instance.IsInDialogue)
                GameManager.Instance.AdvanceDialogue();
            else
                playerInteraction.Interact();

            bool isInDialogue = GameManager.Instance.IsInDialogue;

            playerMovement.SetMovementLocked(isInDialogue);
            playerInteraction.SetPromptSuppressed(isInDialogue);
        }
    }
}
