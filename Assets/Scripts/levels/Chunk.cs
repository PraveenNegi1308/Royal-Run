using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
  [SerializeField] GameObject fencePrefabs;
  [SerializeField] float[] lanes = { -2.5f, 0f, 2.5f }; // Example lane positions
  [SerializeField] GameObject applePrefab;
  [SerializeField] GameObject coinPrefab;


  [SerializeField] float appleSpawnChance = 0.3f; // 30% chance to spawn an apple
  [SerializeField] float coinSpawnChance = 0.5f; // 50% chance to spawn a coin
  [SerializeField] float coinSeparationDistance = 2f; // Minimum distance between coins
  
   Level_Generator _Generator;
    ScoreManager scoreManager;

    List<int> availableLanes = new List<int> { 0, 1, 2 }; // Total number of lanes
    void Start()
    {
        SpawnFence();
        SpawnApples();
        SpawnCoin();
    }

    public void Init(Level_Generator generator, ScoreManager scoreManager)
    {
        this._Generator = generator;
        this.scoreManager = scoreManager;
        // This method can be used to initialize the chunk with a reference to the Level_Generator if needed
    }

    void SpawnFence()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length); // Randomly choose to spawn 1 to 3 fences

        for (int i = 0; i < fencesToSpawn; i++)
        {
            int selectedLane = SelectLane(); // Remove the selected lane to avoid duplicates

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefabs, spawnPosition, Quaternion.identity, this.transform);

        }


    }

    int SelectLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }

    void SpawnApples()
    {
        if (Random.value > appleSpawnChance || availableLanes.Count <= 0) return; // Check if we should spawn an apple and if there are available lanes
       
       
        
        int selectedLane = SelectLane(); // Remove the selected lane to avoid duplicates

        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Apple NewApple = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>();
        NewApple.Init(_Generator); // Initialize the apple with a reference to the Level_Generator
    }

    void SpawnCoin()
    {
        if (Random.value > coinSpawnChance || availableLanes.Count <= 0 ) return; // Check if we should spawn a coin
       
        int selectedLane = SelectLane(); // Remove the selected lane to avoid duplicates

        int maxCoinsToSpawn = 6;
        int coinSpawn = Random.Range(1, maxCoinsToSpawn ); // Randomly choose how many coins to spawn

        float topSpawnZ = transform.position.z + (coinSeparationDistance * 2);
        for (int i = 0; i < coinSpawn; i++)
        {
            float spawnZ = topSpawnZ - (i * coinSeparationDistance);


            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, spawnZ);
            Coin newCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoreManager);
        }

    }

}
