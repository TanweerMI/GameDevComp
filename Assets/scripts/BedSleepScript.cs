using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedSleepScript : MonoBehaviour
{

    public InteractScript interactionBool;
    public ObjectSpawner objectSpawner;
    public FadeInFadeOut fadee;
    public float fadeDuration = 2f;
    public float currentDuration = 2f;
    public bool isSleeping;

    // Start is called before the first frame update
    void Start()
    {
        if (interactionBool == null)
        {
            interactionBool = FindObjectOfType<InteractScript>();
        }
        if (objectSpawner == null)
        {
            objectSpawner = FindObjectOfType<ObjectSpawner>();
        }
        if (fadee == null)
        {
            fadee = FindObjectOfType<FadeInFadeOut>();
        }
    }

    public void Update()
    {
        if (isSleeping)
        {
            currentDuration -= Time.deltaTime;
            fadee.fadeInn(); ;
            if (currentDuration <= 0)
            {
                //PUT ALL OF YOUR AFTER SLEEP LOGIC HERE
                objectSpawner.canSpawn = true;
                fadee.fadeOutt();
                currentDuration = fadeDuration;
                isSleeping = false;
            }
        }
    }


    public void SleepAction()
    {
        isSleeping = true;
    }
}
