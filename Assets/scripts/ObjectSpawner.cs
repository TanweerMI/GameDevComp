using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour {


    public float spawnRate = 1f; //seconds
    public GameObject[] objectToSpawn;
    public bool canSpawn = true;

    public float spawnAfterHowManySeconds = 2f;



	private void Start() {
        StartCoroutine(spawner());
	}

    private IEnumerator spawner() {
        WaitForSeconds wait = new WaitForSeconds(spawnRate);

        while (canSpawn) {
            yield return wait;
            int rand = Random.Range(0, objectToSpawn.Length);
            GameObject toSpawn = objectToSpawn[rand];

            Instantiate(toSpawn, transform.position, Quaternion.identity);
		}
	}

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
}
