using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class postProcessCameraController : MonoBehaviour {

    /*
    randomly select a post prosessing thing
    example, there r gonna be game objects with the "cold" profile
    there might be some with "hot" profile, etc etc
    going to randomly select one and send it everytime the sleep script is called
    */

    public PostProcessVolume masterPostVolume;
    public PostProcessVolume[] allPostProcessingVolumes;

    public bool isOn = false;

    public bool isHot = false;
    public bool isCold = false;
    

    // Start is called before the first frame update
    void Start() {

        isOn = false;
        foreach (var volume in allPostProcessingVolumes) {
            volume.enabled = false;
        }
        //applyRandomProfile();
    }

    
    public void applyRandomProfile() {
        //isOn = true;

        int randomIndex = Random.Range(0, allPostProcessingVolumes.Length);
        for (int i = 0; i < allPostProcessingVolumes.Length; i++) {
            // Disable all volumes 
            allPostProcessingVolumes[i].enabled = false;
        }

        //enable only that one
        PostProcessVolume randomVolume = allPostProcessingVolumes[randomIndex];
        randomVolume.enabled = true;

        masterPostVolume = randomVolume;
        Debug.Log(randomVolume);
        //Debug.Log(masterPostVolume.tag);


        if (masterPostVolume.CompareTag("cold")) {
            isCold = true;
            isHot = false;

		}
        else if (masterPostVolume.CompareTag("hot")) {
            isHot = true;
            isCold = false;
		}
        


        //PostProcessVolume returnedMaster = setProfile(masterPostVolume);
        //Debug.Log(returnedMaster.tag);



        //to go back to original, remove the function below and setProfile line and the 
        //returnedmaster line
        //isOn = false;

    }


    /*
    //need this for referencing in the weather affecting script, i need it to set the postVolume
    public PostProcessVolume setProfile(PostProcessVolume master) {
        return master;
	}
    */




    // Update is called once per frame
    void Update() {
        
    }
}
