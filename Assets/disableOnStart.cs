using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disableOnStart : MonoBehaviour {

    public GameObject[] dialogues;
    public Dialogue sleepDialogue;

	// Start is called before the first frame update
	void Start()
    {
        sleepDialogue= dialogues[1].GetComponent<Dialogue>();
        foreach (GameObject dialogue in dialogues)
        { 
            dialogue.SetActive(false);
        }
    }

    public void SleepAttempt()
    {
        sleepDialogue.enable();
        dialogues[1].SetActive(true);
    }
}
