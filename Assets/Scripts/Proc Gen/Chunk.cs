using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [Header("Chunk Prefabs")]
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject shieldPrefab;
    [Header("Chunk Prefabs settings")]
    [Tooltip("Change how often apple will be spawned")]
    [SerializeField] float appleSpawnChance = .15f;
    [Tooltip("Change how often coin will be spawned")]
    [SerializeField] float coinSpawnChance = .5f;
    [SerializeField] float shieldSpawnChance = .1f;
    [Header("Difficulty settings")]
    [Tooltip("Time in seconds for max fence spawn difficulty")]
    [SerializeField] float difficultyRampTime = 60f;
    [SerializeField] float chunkLength = 10f;
    [Header("Spawning Lanes of Chunk Prefabs")]
    [SerializeField] float[] lanes = { -2.5f, 0f, 2.5f };
    List<int> availableLanes = new List<int> { 0, 1, 2 };
    
    LevelGenerator levelGenerator;
    PlayerControler playerControler;
    ScoreManager scoreManager;
    PlayerCollisionHandler playerCollisionHandler;

    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoin();
        SpawnShield();
    }

    public void Init(LevelGenerator levelGenerator, ScoreManager scoreManager, PlayerCollisionHandler playerCollisionHandler)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
        this.playerCollisionHandler = playerCollisionHandler;
    }
    void SpawnFences()
    {

        float difficulty = Mathf.Clamp01(Time.time / difficultyRampTime);
        int maxAllowedFences = lanes.Length - 1;    // Zawsze zostaje przynajmniej 1 wolny pas
        int maxFencesToSpawn = Mathf.RoundToInt(Mathf.Lerp(1f, maxAllowedFences, difficulty));
        int fencesToSpawn = Random.Range(0, maxFencesToSpawn + 1);

        //int fencesToSpawn = Random.Range(0, lanes.Length);

        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLanes.Count <= 0) break;

            int selectedLane = SelectedLane();

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }



    void SpawnApple()
    {
        if (Random.value > appleSpawnChance || availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();

        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Apple newApple = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>();
        newApple.Init(levelGenerator);
    }

    void SpawnCoin()
    {
        if (Random.value > coinSpawnChance || availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();
        int coinCount = Random.Range(1, 6); // od 1 do 5 monet
        float spacing = 2f; // odstęp między monetami

        float chunkStartZ = transform.position.z - (chunkLength / 2f);

        for (int i = 0; i < coinCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                lanes[selectedLane],                   // X — pas ruchu (lane)
                transform.position.y,                  // Y — wysokość
                chunkStartZ + i * spacing     // Z — co 2 jednostki
            );

            Coin newCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoreManager);
        }
    }

    void SpawnShield()
    {
        if (Random.value > shieldSpawnChance || availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();
        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Shield newShield = Instantiate(shieldPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Shield>();
        newShield.Init(playerCollisionHandler);
    }

    
    int SelectedLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}
