using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantMenu : MonoBehaviour
{
    public GameObject menu;
    public GameObject player;
    public GameObject bushyPlant;
    public GameObject foodPlant1;
    public GameObject foodPlant2;
    public GameObject aloeVera;
    public GameObject jutePlant;
    public GameObject plant1;
    public GameObject plant2;
    public GameObject currentPlant;

    public float prevSpeed;

    PlantScript plantScript1;
    PlantScript plantScript2;
    PlayerMovement playerMovement;

    void Start()
    {
        menu.SetActive(false);
        playerMovement = player.GetComponent<PlayerMovement>();
        plantScript1 = plant1.GetComponent<PlantScript>();
        plantScript2 = plant2.GetComponent<PlantScript>();
        prevSpeed = playerMovement.moveSpeed;
    }

    private void Update()
    {
        if (plantScript1.currentPlant != null)
        {
            currentPlant = plantScript1.currentPlant;
        }
        else if (plantScript2.currentPlant != null)
        {
            currentPlant = plantScript2.currentPlant;
        }
        else
        {
            currentPlant = null;
        }
    }

    public void OnButtonPress()
    {
        menu.SetActive(true);
        playerMovement.moveSpeed = 0f;
    }

    public void XButton()
    {
        menu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }

    public void ChoiceSelection1()
    {
        Instantiate(bushyPlant, currentPlant.transform.position, currentPlant.transform.rotation);
        XButton();
    }

    public void ChoiceSelection2()
    {
        Instantiate(foodPlant1, currentPlant.transform.position, currentPlant.transform.rotation);
        XButton();
    }

    public void ChoiceSelection3()
    {
        Instantiate(foodPlant2, currentPlant.transform.position, currentPlant.transform.rotation);
        XButton();
    }

    public void ChoiceSelection4()
    {
        Instantiate(aloeVera, currentPlant.transform.position, currentPlant.transform.rotation);
        XButton();
    }
    public void ChoiceSelection5()
    {
        Instantiate(jutePlant, currentPlant.transform.position, currentPlant.transform.rotation);
        XButton();
    }
}
