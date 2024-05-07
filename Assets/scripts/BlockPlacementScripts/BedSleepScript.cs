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
    public disableOnStart disableOnStart;
    public EndGame endGame;
    public OpenPole openPole;
    public OpenMenu openMenu;

    public float fadeDuration = 2f;
    public float barDec = 5f;
    public float oxyBarVal = 100f;
    public string oasisTag = "oasisDest";
    public string oreTag = "oreDest";

    public float currentDuration;
    public bool isSleeping;
    public bool hasSlept;

    // Start is called before the first frame update
    void Start() {
        currentDuration = fadeDuration;
        disableOnStart = FindAnyObjectByType<disableOnStart>();
        openPole = FindAnyObjectByType<OpenPole>();
        endGame = FindAnyObjectByType<EndGame>();
        openMenu = FindAnyObjectByType<OpenMenu>();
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
        hasSlept = false;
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
                //destroying, spawning and fade effect
                //finding and then deleting
                GameObject[] oasisObjects = GameObject.FindGameObjectsWithTag(oasisTag);
                foreach (GameObject oasisObj in oasisObjects) {
                    Destroy(oasisObj);
                }

                GameObject[] oreObjects = GameObject.FindGameObjectsWithTag(oreTag);
                foreach (GameObject oreObj in oreObjects) {
                    Destroy(oreObj);
                }

                BlueOreobjectSpawner.canSpawn = true;
                fadee.fadeOutt();
                endGame.CheckGrowth();
                int breakdown = Random.Range(1, 10);
                if (breakdown == 5)
                {
                    openPole.brokeDown = true;
                }
                if (!openMenu.craftedMini)
                {
                    disableOnStart.NoMinimap();
                }
                currentDuration = fadeDuration;
                hasSlept = true;
                isSleeping = false;
                
                //post processing
                postController.applyRandomProfile();
                if (postController.isHot)
                {
                    disableOnStart.HotWeather();
                }
                else if (postController.isCold)
                {
                    disableOnStart.ColdWeather();
                }
                //setting bar value to original
                oxyBar.BarValue = oxyBarVal;
            }
            
        }
    }

   
    public void SleepAction() {
        if (oxyBar.BarValue <= 50f) {
            isSleeping = true;
        }
        else
        {
            disableOnStart.SleepAttempt();
        }
    }
}
