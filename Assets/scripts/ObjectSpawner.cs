using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour {


    //public float spawnRate = 1f; //seconds
    public GameObject[] objectToSpawn;

    //this will be referenced in the sleep script
    public bool canSpawn;

    //public float spawnAfterHowManySeconds = 2f;
    public Vector2 spawnPosJitter;
    public int howManyToSpawn = 1;

    public Vector2 exclusionZoneCenter; // Center of the exclusion zone
    public Vector2 exclusionZoneSize; // Size of the exclusion zone - 10, 10 

    void Start()
    {
        canSpawn = true;
        if (canSpawn)
        {
            int spawnedCount = 0;
            while (spawnedCount < howManyToSpawn)
            {
                int rand = Random.Range(0, objectToSpawn.Length);
                GameObject toSpawn = objectToSpawn[rand];

                Vector2 v2SpawnPos = GetValidSpawnPosition();

                Instantiate(toSpawn, v2SpawnPos, Quaternion.identity);
                //Debug.Log("Spawned " + toSpawn.name);

                spawnedCount++;
            }

            canSpawn = false;
        }
    }

    private void Update() {
        if (canSpawn) {
            int spawnedCount = 0;
            while (spawnedCount < howManyToSpawn) {
                int rand = Random.Range(0, objectToSpawn.Length);
                GameObject toSpawn = objectToSpawn[rand];

                Vector2 v2SpawnPos = GetValidSpawnPosition();

                Instantiate(toSpawn, v2SpawnPos, Quaternion.identity);
                //Debug.Log("Spawned " + toSpawn.name);

                spawnedCount++;
            }

            canSpawn = false;
        }
    }


    //maths
    private Vector2 GetValidSpawnPosition() {
        Vector2 potentialSpawnPos;
        do {
            potentialSpawnPos = transform.position;
            potentialSpawnPos += new Vector2(spawnPosJitter.x * (Random.value - 0.5f), spawnPosJitter.y * (Random.value - 0.5f));
        } while (IsInExclusionZone(potentialSpawnPos));

        //Debug.Log(potentialSpawnPos);
        return potentialSpawnPos;
    }

    private bool IsInExclusionZone(Vector2 spawnPos) {
        return (spawnPos.x > exclusionZoneCenter.x - exclusionZoneSize.x / 2 &&
                spawnPos.x < exclusionZoneCenter.x + exclusionZoneSize.x / 2 &&
                spawnPos.y > exclusionZoneCenter.y - exclusionZoneSize.y / 2 &&
                spawnPos.y < exclusionZoneCenter.y + exclusionZoneSize.y / 2);
    }

}
