using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disableOnStart : MonoBehaviour {

    public GameObject[] dialogues;
    public Dialogue sleepDialogue;
    public Dialogue waterDialogue;
    public Dialogue gatherDialogue;
    public Dialogue crafterDialogue;
    public Dialogue miniDialogue;
    public Dialogue hotDialogue;
    public Dialogue coldDialogue;

    // Start is called before the first frame update
    void Start()
    {
        sleepDialogue = dialogues[1].GetComponent<Dialogue>();
        waterDialogue = dialogues[2].GetComponent<Dialogue>();
        gatherDialogue = dialogues[3].GetComponent<Dialogue>();
        crafterDialogue = dialogues[4].GetComponent<Dialogue>();
        miniDialogue = dialogues[5].GetComponent<Dialogue>();
        hotDialogue = dialogues[6].GetComponent<Dialogue>();
        coldDialogue = dialogues[7].GetComponent<Dialogue>();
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

    public void WaterPick()
    {
        waterDialogue.enable();
        dialogues[2].SetActive(true);
    }

    public void GatherWater()
    {
        gatherDialogue.enable();
        dialogues[3].SetActive(true);
    }

    public void CrafterBroke()
    {
        crafterDialogue.enable();
        dialogues[4].SetActive(true);
    }
    public void NoMinimap()
    {
        miniDialogue.enable();
        dialogues[5].SetActive(true);
    }
    public void HotWeather()
    {
        hotDialogue.enable();
        dialogues[6].SetActive(true);
    }
    public void ColdWeather()
    {
        coldDialogue.enable();
        dialogues[7].SetActive(true);
    }
}
