using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Scriptable Objects/DialogueData")]
public class DialogueData : ScriptableObject
{
    [SerializeField] private List<Dialogue> dialogues;

    public IReadOnlyList<Dialogue> Dialogues => dialogues;
}
