using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] Cans;
    public float startDelay = 1.0f;
    public float spawninterval = 2.0f;
    
    public void SpawnCans()
    {
        InvokeRepeating("spawner", startDelay, spawninterval);
    }

    private void spawner()
    {
        int totalObjects = Random.Range(0, Cans.Length);
        Instantiate(Cans[totalObjects], transform.position, Cans[totalObjects].transform.rotation);
    }
}
