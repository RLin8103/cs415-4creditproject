using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject energyOrbPrefab;
    [SerializeField] private GameObject hazardPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float initialOrbSpawnInterval = 3f;
    [SerializeField] private float initialHazardSpawnInterval = 5f;
    [SerializeField] private int maxOrbs = 10;
    [SerializeField] private int maxHazards = 5;

    [Header("Spawn Area")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-8f, -4f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(8f, 4f);

    [Header("Difficulty Ramp")]
    [SerializeField] private float difficultyRampInterval = 20f;
    [SerializeField] private float spawnRateIncrease = 0.8f; // Multiply interval by this
    [SerializeField] private float hazardSpeedIncrease = 0.5f; // Add this to hazard speed

    private float orbSpawnInterval;
    private float hazardSpawnInterval;
    private float orbSpawnTimer = 0f;
    private float hazardSpawnTimer = 0f;
    private float difficultyRampTimer = 0f;
    private bool isSpawning = false;

    private List<GameObject> spawnedOrbs = new List<GameObject>();
    private List<GameObject> spawnedHazards = new List<GameObject>();
    private float currentHazardSpeedBonus = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        orbSpawnInterval = initialOrbSpawnInterval;
        hazardSpawnInterval = initialHazardSpawnInterval;
    }

    private void Update()
    {
        if (!isSpawning) return;

        // Spawn orbs
        orbSpawnTimer += Time.deltaTime;
        if (orbSpawnTimer >= orbSpawnInterval)
        {
            orbSpawnTimer = 0f;
            SpawnOrb();
        }

        // Spawn hazards
        hazardSpawnTimer += Time.deltaTime;
        if (hazardSpawnTimer >= hazardSpawnInterval)
        {
            hazardSpawnTimer = 0f;
            SpawnHazard();
        }

        // Difficulty ramp
        difficultyRampTimer += Time.deltaTime;
        if (difficultyRampTimer >= difficultyRampInterval)
        {
            difficultyRampTimer = 0f;
            IncreaseDifficulty();
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        orbSpawnTimer = 0f;
        hazardSpawnTimer = 0f;
        difficultyRampTimer = 0f;
        orbSpawnInterval = initialOrbSpawnInterval;
        hazardSpawnInterval = initialHazardSpawnInterval;
        currentHazardSpeedBonus = 0f;

        // Spawn initial orbs
        for (int i = 0; i < 3; i++)
        {
            SpawnOrb();
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    private void SpawnOrb()
    {
        // Clean up null references
        spawnedOrbs.RemoveAll(orb => orb == null);

        if (spawnedOrbs.Count >= maxOrbs) return;
        if (energyOrbPrefab == null) return;

        Vector2 spawnPos = GetRandomSpawnPosition();
        GameObject orb = Instantiate(energyOrbPrefab, spawnPos, Quaternion.identity);
        spawnedOrbs.Add(orb);
    }

    private void SpawnHazard()
    {
        // Clean up null references
        spawnedHazards.RemoveAll(hazard => hazard == null);

        if (spawnedHazards.Count >= maxHazards) return;
        if (hazardPrefab == null) return;

        Vector2 spawnPos = GetRandomSpawnPosition();
        GameObject hazard = Instantiate(hazardPrefab, spawnPos, Quaternion.identity);
        
        // Apply speed bonus
        Hazard hazardScript = hazard.GetComponent<Hazard>();
        if (hazardScript != null)
        {
            hazardScript.SetMoveSpeed(3f + currentHazardSpeedBonus);
        }

        spawnedHazards.Add(hazard);
    }

    private Vector2 GetRandomSpawnPosition()
    {
        float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
        return new Vector2(x, y);
    }

    private void IncreaseDifficulty()
    {
        // Decrease spawn intervals (spawn faster)
        orbSpawnInterval *= spawnRateIncrease;
        hazardSpawnInterval *= spawnRateIncrease;

        // Increase hazard speed
        currentHazardSpeedBonus += hazardSpeedIncrease;

        // Clamp to prevent too extreme values
        orbSpawnInterval = Mathf.Max(orbSpawnInterval, 1f);
        hazardSpawnInterval = Mathf.Max(hazardSpawnInterval, 2f);

        Debug.Log($"Difficulty increased! Orb interval: {orbSpawnInterval:F1}s, Hazard interval: {hazardSpawnInterval:F1}s, Speed bonus: +{currentHazardSpeedBonus:F1}");
    }

    public void ClearAllSpawned()
    {
        foreach (GameObject orb in spawnedOrbs)
        {
            if (orb != null)
            {
                Destroy(orb);
            }
        }
        spawnedOrbs.Clear();

        foreach (GameObject hazard in spawnedHazards)
        {
            if (hazard != null)
            {
                Destroy(hazard);
            }
        }
        spawnedHazards.Clear();
    }
}

