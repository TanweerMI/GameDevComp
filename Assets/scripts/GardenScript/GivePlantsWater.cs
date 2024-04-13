using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GivePlantsWater : MonoBehaviour 
{
    public PlantMenu plantMenu;
    public PlantScript plantScript;


    void Start()
    {
        plantMenu = FindObjectOfType<PlantMenu>();
        plantScript = FindAnyObjectByType<PlantScript>();
    }



    //get the tag of the plant and then do it
    public void feedPlants() 
    {
        if (plantMenu.currentPlant != null)
        {
            plantMenu.currentPlant.GetComponent<PlantScript>().isWatered = true;
            Destroy(gameObject);
        }
	}
}
