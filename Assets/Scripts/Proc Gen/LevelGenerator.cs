using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class LevelGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CameraControler cameraControler;
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject checkpoint;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] PlayerControler playerControler;
    [SerializeField] PlayerCollisionHandler playerCollisionHandler;

    [Header("Level Settings")]
    [Tooltip("The amount of chunks we start with")]
    [SerializeField] int startingChunksAmount = 12;
    [Tooltip("Do not change chunk length value unless chunk prefab size reflexts change")]
    [SerializeField] int checkpointSpawnInterval = 8;
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 20f;
    [SerializeField] float minGravityZ = -22f;
    [SerializeField] float maxGravityZ = -2f;
    private int totalChunksSpawned = 0;

    List<GameObject> chunks = new List<GameObject>();

    void Start()
    {
        SpawnChunks();
    }

    void Update()
    {
        MoveChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount, float sideSpeedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);

        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;

            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);

            cameraControler.ChangeCameraFOV(speedAmount);
        }
        
        playerControler.IncreaseMoveSpeed(sideSpeedAmount);
    }

    void SpawnChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpawnChunkAtPosition(transform.position.z + (i * chunkLength));
            
        }
    }

    void SpawnChunkAtPosition(float zPos)
    {
        Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y, zPos);
        GameObject newChunkGO = ChooseChunkToSpawn(spawnPos);
        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager, playerCollisionHandler);
        totalChunksSpawned++;
    }

    private GameObject ChooseChunkToSpawn(Vector3 spawnPos)
    {
        GameObject newChunkGO;
        if (totalChunksSpawned % checkpointSpawnInterval == 0 && totalChunksSpawned != 0)
        {
            newChunkGO = Instantiate(checkpoint, spawnPos, Quaternion.identity, chunkParent);

        }
        else
        {
            GameObject chunkPrefab = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
            newChunkGO = Instantiate(chunkPrefab, spawnPos, Quaternion.identity, chunkParent);
        }

        return newChunkGO;
    }

    void MoveChunks()
    {
        // Tworzymy nową listę, by nie usuwać z oryginalnej podczas iteracji
        List<GameObject> chunksToRemove = new List<GameObject>();

        foreach (GameObject chunk in chunks)
        {
            if (chunk == null) continue;

            chunk.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

            // Jeśli chunk przesunął się za kamerę o długość chunku – usuń go i dodaj nowy
            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunksToRemove.Add(chunk);
            }
        }

        // Usuwamy stare i dodajemy nowe na końcu
        foreach (GameObject chunk in chunksToRemove)
        {
            chunks.Remove(chunk);
            Destroy(chunk);

            // Dodaj nowy chunk na końcu poziomu
            float lastZ = GetLastChunkZ();
            SpawnChunkAtPosition(lastZ + chunkLength);
        }
    }

    float GetLastChunkZ()
    {
        if (chunks.Count == 0) return transform.position.z;
        return chunks[chunks.Count - 1].transform.position.z;
    }
}
