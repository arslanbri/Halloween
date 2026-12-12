using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject fallingObjectPrefab; // Reference to the object prefab to be spawned
    public float spawnInterval = 2f; // Time interval between spawns
    public float spawnRangeX = 8f; // Range along the X-axis where objects can spawn

    private float spawnCooldown; // Timer for the spawn interval

    private void Start()
    {
        spawnCooldown = spawnInterval; // Initialize the timer for the first spawn
    }

    private void Update()
    {
        // Countdown the spawn timer
        spawnCooldown -= Time.deltaTime;
        
        // Check if it's time to spawn a new object
        if (spawnCooldown <= 0)
        {
            SpawnObject(); // Spawn a new object
            spawnCooldown = spawnInterval; // Reset the timer
        }
    }

    private void SpawnObject()
    {
        // Generate a random X position within the specified range
        float spawnPosX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector2 spawnPosition = new Vector2(spawnPosX, transform.position.y);

        // Spawn the object at the random position
        Instantiate(fallingObjectPrefab, spawnPosition, Quaternion.identity);
    }
}





