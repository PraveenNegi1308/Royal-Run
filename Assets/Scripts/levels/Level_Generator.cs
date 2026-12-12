using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Level_Generator : MonoBehaviour
{
    [Header("Level Generator Settings")]
    [SerializeField] CameraController CameraController;
    [SerializeField] GameObject[] chunkPrefab;
    [SerializeField] GameObject CheckpointChunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager; // Add this field to reference ScoreManager

    [Header("Level Generator Variables")]
    [SerializeField] int numberOfChunks = 12;
    [SerializeField] int CheckpointChunkInterval = 8;
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float movespeed = 8f;
    [SerializeField] float minMovespeed = 2f;
    [SerializeField] float maxMovespeed = 12f;
    [SerializeField] float minGravityz = -22f;
    [SerializeField] float maxGravityz = -2f;


    //GameObject[] chunks = new GameObject[12];
    List<GameObject> Chunks = new List<GameObject>();
    int chunkSpawned = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnStartingChunks();
    }

    void Update()
    {
        moveChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        float newMovespeed = movespeed + speedAmount;
        newMovespeed = Mathf.Clamp(newMovespeed, minMovespeed, maxMovespeed);
        

        if (newMovespeed != movespeed)
        {

            newMovespeed = movespeed;

            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityz, maxGravityz);

            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Physics.gravity.z - speedAmount);
            CameraController.ChangeFOV(speedAmount);

        }



    }

    private void SpawnStartingChunks()
    {
        for (int i = 0; i < numberOfChunks; i++)
        {
            SpawnChunk();
        }
    }

    private void SpawnChunk()
    {
        float chunkPositionZ = CalculateSpawnposZ();

        Vector3 chunkPosition = new Vector3(transform.position.x, transform.position.y, chunkPositionZ);
        GameObject ChunksToSpwan = ChooseChunksSpawned();
        GameObject newChunkG0 = Instantiate(ChunksToSpwan, chunkPosition, Quaternion.identity, chunkParent);

        Chunks.Add(newChunkG0);
        Chunk NewChunk = newChunkG0.GetComponent<Chunk>();
        NewChunk.Init(this, scoreManager); // Pass scoreManager as required

        chunkSpawned++;
    }

    private GameObject ChooseChunksSpawned()
    {
        GameObject ChunksToSpwan;

        if (chunkSpawned % CheckpointChunkInterval == 0 && chunkSpawned != 0)
        {
            ChunksToSpwan = CheckpointChunkPrefab;
        }
        else
        {
            ChunksToSpwan = chunkPrefab[Random.Range(0, chunkPrefab.Length)];
        }

        return ChunksToSpwan;
    }

    private float CalculateSpawnposZ()
    {
        float chunkPositionZ;
        if (Chunks.Count == 0)
        {
            chunkPositionZ = transform.position.z;
        }
        else
        {

            chunkPositionZ = Chunks[Chunks.Count - 1].transform.position.z + chunkLength;
        }

        return chunkPositionZ;
    }
    void moveChunks()
    {
        for (int i = 0; i < Chunks.Count; i++)
        {
            GameObject chunk = Chunks[i];
            chunk.transform.Translate(Vector3.back * movespeed * Time.deltaTime);

            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                Chunks.Remove(chunk);
                Destroy(chunk);
                SpawnChunk();
            }  
        }
               
    }
}


