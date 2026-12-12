using UnityEngine;

public class Checkppoint : MonoBehaviour
{
    [SerializeField] float checkpointTimeExtension = 5f;
    [SerializeField] float spawnTimeDecrease = 0.1f;

    GameManager gameManager;
    ObstacleSpawner obstacleSpawner;

    const string playerTag = "Player";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        obstacleSpawner = FindFirstObjectByType<ObstacleSpawner>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            gameManager.AddTime(checkpointTimeExtension);
            obstacleSpawner.DeceareaseSpawnTime(spawnTimeDecrease);
        }
    }
}
