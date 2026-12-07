using UnityEngine;

[System.Serializable]
public struct Dialogue
{
    [SerializeField] private string speakerName;
    [SerializeField] private string dialogueText;
    [SerializeField] private Sprite speakerPortrait;

    public string SpeakerName => speakerName;
    public string DialogueText => dialogueText;
    public Sprite SpeakerPortrait => speakerPortrait;
}
