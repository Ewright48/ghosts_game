using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSpawnOnLoad : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        string spawnId = SceneTransitionData.ConsumeTargetSpawn();
        if (string.IsNullOrEmpty(spawnId)) return;

        foreach (var point in FindObjectsByType<SpawnPoint>(FindObjectsInactive.Exclude))
        {
            if (point.SpawnId == spawnId)
            {
                Vector2 pos = point.transform.position;
                transform.position = pos;
                rb.position = pos;
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        Debug.LogWarning($"PlayerSpawnOnLoad: точка спавна '{spawnId}' не найдена в сцене {gameObject.scene.name}");
    }
}