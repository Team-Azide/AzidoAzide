using UnityEngine;
using UnityEngine.Serialization;

public class PlayerCharacterSelector : MonoBehaviour
{
    public enum Character
    {
        Anion,
        Casion
    }

    [SerializeField] private Character startingCharacter = Character.Anion;
    [SerializeField] private PlayerMovement anion;
    [FormerlySerializedAs("kashion")]
    [SerializeField] private PlayerMovement casion;
    [SerializeField] private CameraFollow cameraFollow;

    private void Awake()
    {
        SetControlledCharacter(startingCharacter);
    }

    public void SetControlledCharacter(Character character)
    {
        if (anion == null || casion == null || anion == casion || cameraFollow == null)
        {
            Debug.LogError("Assign Anion, Casion, and Camera Follow before selecting a character.", this);
            return;
        }

        PlayerMovement selected = character == Character.Anion ? anion : casion;
        PlayerMovement previous = selected == anion ? casion : anion;

        previous.gameObject.SetActive(false);
        selected.gameObject.SetActive(true);
        cameraFollow.SetTarget(selected.transform);
    }
}
