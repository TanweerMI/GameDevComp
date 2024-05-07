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
        //disable all volumes in the starting of the screen
        foreach (var volume in allPostProcessingVolumes) {
            volume.enabled = false;
        }
        //applyRandomProfile();
    }


    
    public void applyRandomProfile() {
        //isOn = true;

        int randomIndex = Random.Range(0, allPostProcessingVolumes.Length);
        for (int i = 0; i < allPostProcessingVolumes.Length; i++) {
            // Disable all volumes bwfoew enabling
            allPostProcessingVolumes[i].enabled = false;
        }

        //probability of the weather being normal and other ones
        int randomNumber = Random.Range(1, 7);

        //normal weather has more prority than the other ones
        if (randomNumber >= 1 && randomNumber <= 4) {
            for (int i = 0; i < allPostProcessingVolumes.Length; i++) {
                //disable everything
                //NORMAL WEATHER
                allPostProcessingVolumes[i].enabled = false;
                Debug.Log("normal weather");
            }
        }
        else {
            //enable only that one
            PostProcessVolume randomVolume = allPostProcessingVolumes[randomIndex];
            randomVolume.enabled = true;

            masterPostVolume = randomVolume;
            Debug.Log(randomVolume);
        }

        if (masterPostVolume.CompareTag("cold")) {
            isCold = true;
            isHot = false;
        }
        else if (masterPostVolume.CompareTag("hot")) {
            isHot = true;
            isCold = false;
        }

        if(randomNumber>=1 && randomNumber <= 4)
        {
            isHot = false;
            isCold = false;
        }
        //isOn = false;

    }

}
