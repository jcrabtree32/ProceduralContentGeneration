using UnityEngine;
using System.Collections.Generic;

public class FlockManager : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject boidPrefab;
    public int numberOfBirds = 50;
    public Vector3 spawnBounds = new Vector3(20, 20, 20);
    private int currentBoidCount;

    [Header("Force Toggles")]
    public bool enableSeparation = true;
    public bool enableAlignment = true;
    public bool enableCohesion = true;
    public bool enableWandering = true;


    [Header("Boid Settings")]
    [Range(0f, 10f)] public float minSpeed = 2f;
    [Range(0f, 10f)] public float maxSpeed = 5f;
    [Range(1f, 20f)] public float perceptionRadius = 4f;
    [Range(0.1f, 10f)] public float separationRadius = 1.5f;
    [Range(1f, 100f)] public float maxSteerForce = 3f;

    [Header("Rule Weights")]
    [Range(0f, 5f)] public float separationWeight = 1.5f;
    [Range(0f, 5f)] public float alignmentWeight = 1.0f;
    [Range(0f, 5f)] public float cohesionWeight = 1.0f;
    [Range(0f, 5f)] public float wanderWeight = 0.5f;


    [Header("Containment")]
    public bool boundsContainment = true;
    public float boundDamping = 2f;

    [Header("Trails")]
    public bool enableTrails = false;
    public GameObject trailPrefab;
    public int maxTrailPoints = 12;
    public float trailSpawnInterval = 0.1f;


    [HideInInspector]
    public List<Boid> allBoids = new List<Boid>();

    void Start()
    {
        for (int i = 0; i < numberOfBirds; i++)
        {
            SpawnOneBoid();
        }

        currentBoidCount = numberOfBirds;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ScatterAllBoids();
        }

        if (Application.isPlaying && numberOfBirds != currentBoidCount)
        {
            UpdateBoidCount();
        }
    }

    void ScatterAllBoids()
    {
        foreach (Boid boid in allBoids)
        {
            boid.Scatter();
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, spawnBounds * 3);
    }
    void SpawnOneBoid()
    {
        Vector3 randomPos = transform.position + new Vector3(
            Random.Range(-spawnBounds.x, spawnBounds.x),
            Random.Range(-spawnBounds.y, spawnBounds.y),
            Random.Range(-spawnBounds.z, spawnBounds.z)
        );

        GameObject boidObject = Instantiate(
            boidPrefab,
            randomPos,
            Quaternion.Euler(0, Random.Range(0, 360), 0)
        );

        Boid boidScript = boidObject.GetComponent<Boid>();
        boidScript.manager = this;
        allBoids.Add(boidScript);
    }

    void UpdateBoidCount()
    {
        if (numberOfBirds > currentBoidCount)
        {
            int toAdd = numberOfBirds - currentBoidCount;
            for (int i = 0; i < toAdd; i++)
            {
                SpawnOneBoid();
            }
        }
        else if (numberOfBirds < currentBoidCount)
        {
            int toRemove = currentBoidCount - numberOfBirds;
            for (int i = 0; i < toRemove; i++)
            {
                int lastIndex = allBoids.Count - 1;
                Boid boid = allBoids[lastIndex];
                allBoids.RemoveAt(lastIndex);
                Destroy(boid.gameObject);
            }
        }

        currentBoidCount = numberOfBirds;
    }
}