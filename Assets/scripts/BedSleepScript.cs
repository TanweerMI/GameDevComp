using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedSleepScript : MonoBehaviour {

    public InteractScript interactionBool;
    public ObjectSpawner objectSpawner;

    //TO DO
    //fade effect
    //plant grow effect

    //public bool sleeping = false;

    // Start is called before the first frame update
    void Start() {
        if (interactionBool == null) {
            interactionBool = FindObjectOfType<InteractScript>();
        }
        if (objectSpawner == null) {
            objectSpawner = FindObjectOfType<ObjectSpawner>();
		}
    }

	private void Update() {
        if (Input.GetKeyDown(interactionBool.interactKey) && interactionBool.isInRange == true) {
            
            //Debug.Log("key pressed: " + interactionBool.interactKey);
            
            //put all of your logic here
            objectSpawner.canSpawn = true;


            //fade effect


            //Debug.Log("can spawn = " + objectSpawner.canSpawn);
            
        }
        
        //sleeping = false;
        //Debug.Log("can spawn = " + objectSpawner.canSpawn);

    }

    /*
	public bool spawnOres() {
        if (interactionBool.isInRange == true) {
            sleeping = true;
            objectSpawner.canSpawn = true;
		}
        return false;
	}
    */

    

    /*
    // Update is called once per frame
    void Update() {
        return;
    }
    */
}
