using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerMovement playerMovement;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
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
}
