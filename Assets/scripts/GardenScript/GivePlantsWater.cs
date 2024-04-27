using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GivePlantsWater : MonoBehaviour 
{
    public PlantMenu plantMenu;
    public PlantScript plantScript;
    public AudioSource src;
    public AudioClip clip;


    void Start()
    {
        plantMenu = FindObjectOfType<PlantMenu>();
        plantScript = FindAnyObjectByType<PlantScript>();
        src = FindAnyObjectByType<AudioSource>();
    }



    //get the tag of the plant and then do it
    public void feedPlants() 
    {
        if (plantMenu.currentPlant != null)
        {
            plantMenu.currentPlant.GetComponent<PlantScript>().isWatered = true;
            src.clip = clip;
            src.Play();
            Destroy(gameObject);
        }
	}
}
