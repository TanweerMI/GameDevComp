using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour {


    //public float spawnRate = 1f; //seconds
    public GameObject[] objectToSpawn;

    //this will be referenced in the sleep script
    public bool canSpawn = false;

    //public float spawnAfterHowManySeconds = 2f;
    public Vector2 spawnPosJitter;
    public int howManyToSpawn = 1;


    private void Update() {
        while (canSpawn) {

            for (int i = 0; i < howManyToSpawn; i++) {
                //yield return wait;
                int rand = Random.Range(0, objectToSpawn.Length);
                GameObject toSpawn = objectToSpawn[rand];

                Vector2 v2SpawnPos = transform.position;
                v2SpawnPos += Vector2.right * spawnPosJitter.x * (Random.value - 0.5f);
                //v2SpawnPos += Vector2.left * spawnPosJitter.x * (Random.value - 0.5f);
                v2SpawnPos += Vector2.up * spawnPosJitter.y * (Random.value - 0.5f);

                Instantiate(toSpawn, v2SpawnPos, Quaternion.identity); //* 20
                Debug.Log("Spanwed ", toSpawn);
            }
            canSpawn = false;
        }
    }
}

    /*
    private IEnumerator spawner() {
        WaitForSeconds wait = new WaitForSeconds(spawnRate);


        while (canSpawn) {
            yield return wait;
            int rand = Random.Range(0, objectToSpawn.Length);
            GameObject toSpawn = objectToSpawn[rand];

            Vector2 v2SpawnPos = transform.position;
            v2SpawnPos += Vector2.right * spawnPosJitter.x * (Random.value - 0.5f);
            //v2SpawnPos += Vector2.left * spawnPosJitter.x * (Random.value - 0.5f);
            v2SpawnPos += Vector2.up * spawnPosJitter.y * (Random.value - 0.5f);

            Instantiate(toSpawn, v2SpawnPos, Quaternion.identity);
            Debug.Log("Spanwed ", toSpawn);
		}
	}
    */

	/*
    public GameObject[] objectsToSpawn; 
    public int numberOfInstances = 1;
    public Vector2 area = new Vector2(10f, 10f);

    private void Start() {
        InstantiateObjects();
    }

    private void InstantiateObjects() {
        // Check if there are prefabs in the array
        if (objectsToSpawn.Length == 0) {
            Debug.Log("no obect assigned");
            return;
        }

        // Calculate the minimum and maximum positions for the area
        Vector2 minPos = (Vector2)transform.position - area / 2f;
        Vector2 maxPos = (Vector2)transform.position + area / 2f;

        for (int i = 0; i < numberOfInstances; i += 1) {
            for (int j = 0; j < numberOfInstances; j++) {
                // Pick a random prefab from the array
                int randomIndex = Random.Range(0, objectsToSpawn.Length);
                GameObject prefab = objectsToSpawn[randomIndex];


                Vector2 randomPos = new Vector2(Random.Range(minPos.x, maxPos.x), Random.Range(minPos.y, maxPos.y));

                // Instantiate the prefab at the random position
                Instantiate(prefab, randomPos, Quaternion.identity, transform);
            }
        }
    }
    */

