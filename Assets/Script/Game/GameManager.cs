using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private DialogueUI dialogueUIPrefab;

    private DialogueUI dialogueUI;

    public bool IsInDialogue => dialogueUI != null && dialogueUI.IsInDialogue;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            if (dialogueUI != null)
                Destroy(dialogueUI.gameObject);

            Instance = null;
        }
    }

    public bool TryStartDialogue(DialogueData dialogueData)
    {
        if (dialogueUI == null)
        {
            if (dialogueUIPrefab == null)
                return false;

            dialogueUI = Instantiate(dialogueUIPrefab);
            DontDestroyOnLoad(dialogueUI.gameObject);
        }

        return dialogueUI.ShowDialogueUI(dialogueData);
    }

    public void AdvanceDialogue()
    {
        if (dialogueUI != null)
            dialogueUI.NextDialogueUI();
    }

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
