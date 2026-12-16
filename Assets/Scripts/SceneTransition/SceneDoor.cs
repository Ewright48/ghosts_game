using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneDoor : MonoBehaviour
{
    [Header("Переход")]
    [SerializeField] private string targetSceneName;
    [SerializeField] private string targetSpawnId;

    [Header("Взаимодействие")]
    [SerializeField] private bool requireKeyPress = false;
    [SerializeField] private Key interactKey = Key.E;

    private bool playerInRange;
    private bool isLoading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading || !other.CompareTag("Player")) return;

        playerInRange = true;

        if (!requireKeyPress)
            TryTransition();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    private void Update()
    {
        if (!requireKeyPress || !playerInRange || isLoading) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current[interactKey].wasPressedThisFrame)
            TryTransition();
    }

    private void TryTransition()
    {
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning($"SceneDoor: не указана целевая сцена на {name}");
            return;
        }

        isLoading = true;
        SceneTransitionData.SetTargetSpawn(targetSpawnId);
        SceneManager.LoadScene(targetSceneName);
    }
}