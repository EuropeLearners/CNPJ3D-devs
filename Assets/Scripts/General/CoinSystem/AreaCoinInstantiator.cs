using UnityEngine;
using System.Collections.Generic;

public class AreaCoinInstantiator : MonoBehaviour
{
    public Transform prefabToSpawn;
    public int numberOfPrefabs = 10;
    public float minimumDistance = 1.0f;
    public Vector2 topLeft;
    public Vector2 bottomRight;

    public float y_Position;

    private List<Vector3> spawnedPositions = new List<Vector3>();

    void Start()
    {
        SpawnPrefabs();
    }

    void SpawnPrefabs()
    {
        int attempts = 0;
        for (int i = 0; i < numberOfPrefabs; i++)
        {
            Vector3 spawnPosition = GetRandomPosition();

            // Check if this position is far enough away from others
            bool validPosition = true;
            foreach (Vector3 otherPosition in spawnedPositions)
            {
                if (Vector3.Distance(spawnPosition, otherPosition) < minimumDistance)
                {
                    validPosition = false;
                    break;
                }
            }

            if (validPosition)
            {
                Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
                spawnedPositions.Add(spawnPosition);
            }
            else
            {
                i--; // Decrement i to retry spawning this prefab
                if (++attempts > 50) // Prevent infinite loops
                {
                    Debug.LogError("Too many attempts, cannot respect minimum distance.");
                    break;
                }
            }
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(topLeft.x, bottomRight.x);
        float z = Random.Range(bottomRight.y, topLeft.y); // Assuming y is up and you're working in the x-z plane
        return new Vector3(x, y_Position, z); // Adjust y coordinate based on your scene needs
    }
}
