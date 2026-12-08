using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private DialogueUI dialogueUIPrefab;

    private DialogueUI dialogueUI;
    private bool isChangingScene;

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

    public void ChangeScene(string sceneName, string targetSpawnId = null)
    {
        if (isChangingScene)
            return;

        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load scene '{sceneName}'. Check the scene list in Build Profiles.", this);
            return;
        }

        StartCoroutine(LoadSceneAndPlacePlayer(sceneName, targetSpawnId));
    }

    private IEnumerator LoadSceneAndPlacePlayer(string sceneName, string targetSpawnId)
    {
        isChangingScene = true;
        try
        {
            yield return SceneManager.LoadSceneAsync(sceneName);

            if (!string.IsNullOrEmpty(targetSpawnId))
                PlacePlayerAtSpawnPoint(targetSpawnId);
        }
        finally
        {
            isChangingScene = false;
        }
    }

    private void PlacePlayerAtSpawnPoint(string targetSpawnId)
    {
        Scene scene = SceneManager.GetActiveScene();
        foreach (SpawnPoint spawnPoint in FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
        {
            if (spawnPoint.gameObject.scene != scene || spawnPoint.Id != targetSpawnId)
                continue;

            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            if (player == null || !player.TryGetComponent(out Rigidbody2D body))
            {
                Debug.LogError($"Scene '{scene.name}' needs a player with a Rigidbody2D to use spawn point '{targetSpawnId}'.", this);
                return;
            }

            body.position = spawnPoint.transform.position;
            body.linearVelocity = Vector2.zero;
            return;
        }

        Debug.LogError($"Spawn point '{targetSpawnId}' was not found in scene '{scene.name}'.", this);
    }
}
