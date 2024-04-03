using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedSleepScript : MonoBehaviour
{

    public InteractScript interactionBool;
    public ObjectSpawner objectSpawner;
    public FadeInFadeOut fadee;
    public float fadeDuration = 2f;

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

    private void Update()
    {
        if (Input.GetKeyDown(interactionBool.interactKey) && interactionBool.isInRange == true)
        {
            StartCoroutine(afterSleep());
        }

        IEnumerator afterSleep()
        {
            //PUT ALL OF YOUR AFTER SLEEP LOGIC HERE
            fadee.fadeInn();
            Debug.Log("fade in");
            yield return new WaitForSeconds(fadeDuration);
            objectSpawner.canSpawn = true;
            fadee.fadeOutt();
            Debug.Log("fade out");
            yield return new WaitForSeconds(fadeDuration);


        }
    }
}
