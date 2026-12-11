using UnityEngine;
using UnityEngine.Serialization;

public class PlayerCharacterSelector : MonoBehaviour
{
    public enum Character
    {
        Anion,
        Kasion
    }

    [SerializeField] private Character startingCharacter = Character.Anion;
    [SerializeField] private PlayerMovement anion;
    [FormerlySerializedAs("kashion")]
    [FormerlySerializedAs("casion")]
    [SerializeField] private PlayerMovement kasion;
    [SerializeField] private CameraFollow cameraFollow;

    private void Awake()
    {
        SetControlledCharacter(startingCharacter);
    }

    public void SetControlledCharacter(Character character)
    {
        if (anion == null || kasion == null || anion == kasion || cameraFollow == null)
        {
            Debug.LogError("Assign Anion, Kasion, and Camera Follow before selecting a character.", this);
            return;
        }

        PlayerMovement selected = character == Character.Anion ? anion : kasion;
        PlayerMovement previous = selected == anion ? kasion : anion;

        previous.gameObject.SetActive(false);
        selected.gameObject.SetActive(true);
        cameraFollow.SetTarget(selected.transform);
    }
}
