using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedSleepScript : MonoBehaviour
{ 
    public InteractScript interactionBool;
    public ObjectSpawner BlueOreobjectSpawner;
    //public ObjectSpawner OasisObjectSpawner;
    public FadeInFadeOut fadee;
    public postProcessCameraController postController;
    public ProgressBar hungerBar;
    public ProgressBar thirstBar;
    public ProgressBar oxyBar;

    public float fadeDuration = 2f;
    public float barDec = 5f;

    public float currentDuration;
    public bool isSleeping;

    // Start is called before the first frame update
    void Start() {
        currentDuration = fadeDuration;

        if (interactionBool == null) {
            interactionBool = FindObjectOfType<InteractScript>();
        }
        if (BlueOreobjectSpawner == null) {
            BlueOreobjectSpawner = FindObjectOfType<ObjectSpawner>();
        }
        if (fadee == null) {
            fadee = FindObjectOfType<FadeInFadeOut>();
        }
        if (postController == null) {
            postController = FindObjectOfType<postProcessCameraController>();
		}
        /*
        if (OasisObjectSpawner == null) {
            OasisObjectSpawner = FindObjectOfType<ObjectSpawner>();

        }
        */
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
                BlueOreobjectSpawner.canSpawn = true;
                //OasisObjectSpawner.canSpawn = true;
                fadee.fadeOutt();
                currentDuration = fadeDuration;
                isSleeping = false;
                
                //post processing
                postController.applyRandomProfile();

                oxyBar.BarValue = 100f;

                /*
                thirstBar.BarValue -= barDec;
                hungerBar.BarValue -= barDec;
                Debug.Log(thirstBar.BarValue);
                Debug.Log(hungerBar.BarValue);
                */
            }
            
        }
    }

   
    public void SleepAction() {
        if (oxyBar.BarValue <= 15f) {
            isSleeping = true;
        }
    }
}
