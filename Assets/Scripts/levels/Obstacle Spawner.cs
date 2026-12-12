using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] ObstaclesPrefabs;
    [SerializeField] float obstaclesSpawnTime = 1f;
    [SerializeField] float MinSpawnTime = 0.1f;
    [SerializeField] Transform obstacleParent;
    [SerializeField] float spawnWidth = 4f;


    void Start()
    {
        
        {
            StartCoroutine(SpawnObstaclesRoutine());
        }
    }

    public void DeceareaseSpawnTime(float amount)
    {
        obstaclesSpawnTime -= amount;
        if (obstaclesSpawnTime < MinSpawnTime)
        {
            obstaclesSpawnTime = MinSpawnTime;
        }
    }


    IEnumerator SpawnObstaclesRoutine()
    {
        while (true)
        {

            GameObject ObstaclePrefab = ObstaclesPrefabs[Random.Range(0, ObstaclesPrefabs.Length)];
            Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(obstaclesSpawnTime);
            Instantiate(ObstaclePrefab, spawnPosition, Random.rotation, obstacleParent);
            
        }
    }

    
}
