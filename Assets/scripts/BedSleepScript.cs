using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedSleepScript : MonoBehaviour
{ 
    public InteractScript interactionBool;
    public ObjectSpawner objectSpawner;
    public FadeInFadeOut fadee;
    public postProcessCameraController postController;

    public float fadeDuration = 2f;
    public float currentDuration;
    public bool isSleeping;

    // Start is called before the first frame update
    void Start() {
        currentDuration = fadeDuration;

        if (interactionBool == null) {
            interactionBool = FindObjectOfType<InteractScript>();
        }
        if (objectSpawner == null) {
            objectSpawner = FindObjectOfType<ObjectSpawner>();
        }
        if (fadee == null) {
            fadee = FindObjectOfType<FadeInFadeOut>();
        }
        if (postController == null) {
            postController = FindObjectOfType<postProcessCameraController>();
		}
    }

    public void Update() {
        if (isSleeping) {

            currentDuration -= Time.deltaTime;
            fadee.fadeInn();

            //post processing weather effect
            /*
            if (postController.isOn == false) {
                postController.applyRandomProfile();
			}
            */
            

            if (currentDuration <= 0) {
                //spawning and fade effect
                objectSpawner.canSpawn = true;
                fadee.fadeOutt();
                currentDuration = fadeDuration;
                isSleeping = false;
                
                //post processing
                postController.applyRandomProfile();
                /*
                if (postController.isCold) {
                    //make hot false
                    
				}
                else if (postController.isHot) {
                    //make cold false
				}
                */


                

            }
            
        }
    }

   
    public void SleepAction() {
        isSleeping = true;
    }
}
