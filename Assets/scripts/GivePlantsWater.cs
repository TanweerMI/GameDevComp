using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GivePlantsWater : MonoBehaviour {
    // Start is called before the first frame update

    public PlantScript plantScript;
    //get the tag of the plant and then do it
    //TANWEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEER FIX THIS
    public void feedPlants() {
        
        plantScript.isWatering = true;
	}

    void Start() {
        plantScript = FindObjectOfType<PlantScript>();
    }
}
