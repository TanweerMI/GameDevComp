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

    public PostProcessVolume volume;
    public PostProcessProfile[] profiles; //like hot, cold, etc - different weather things
    //public bool disable;

    public bool isOn;

    
    

    // Start is called before the first frame update
    void Start() {

        //isOn = false;
        //volume.enabled = false;


        applyRandomProfile();
    }

    public void applyRandomProfile() {
        return;
	}



    // Update is called once per frame
    void Update() {
        
    }
}
