using UnityEngine;

public class PlayerCharacterSelector : MonoBehaviour
{
    public enum Character
    {
        Anion,
        Kashion
    }

    [SerializeField] private Character startingCharacter = Character.Anion;
    [SerializeField] private PlayerMovement anion;
    [SerializeField] private PlayerMovement kashion;
    [SerializeField] private CameraFollow cameraFollow;

    private void Awake()
    {
        SetControlledCharacter(startingCharacter);
    }

    public void SetControlledCharacter(Character character)
    {
        if (anion == null || kashion == null || anion == kashion || cameraFollow == null)
        {
            Debug.LogError("Assign Anion, Kashion, and Camera Follow before selecting a character.", this);
            return;
        }

        PlayerMovement selected = character == Character.Anion ? anion : kashion;
        PlayerMovement previous = selected == anion ? kashion : anion;

        previous.gameObject.SetActive(false);
        selected.gameObject.SetActive(true);
        cameraFollow.SetTarget(selected.transform);
    }
}
