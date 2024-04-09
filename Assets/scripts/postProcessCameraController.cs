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
    

    // Start is called before the first frame update
    void Start() {

        isOn = false;
        foreach (var volume in allPostProcessingVolumes) {
            volume.enabled = false;
        }
        //applyRandomProfile();
    }

    
    public PostProcessVolume applyRandomProfile() {
        //isOn = true;

        int randomIndex = Random.Range(0, allPostProcessingVolumes.Length);
        PostProcessVolume randomVolume = allPostProcessingVolumes[randomIndex];
        randomVolume.enabled = true;

        masterPostVolume = randomVolume;
        Debug.Log(randomVolume);
        Debug.Log(masterPostVolume.tag);

        return masterPostVolume;

        //to go back to original, make it a void function and remove return masterpostvolume
        //isOn = false;

    }





    // Update is called once per frame
    void Update() {
        
    }
}
