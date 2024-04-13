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
    public GameObject instantiated;

    public float prevSpeed;

    PlantScript plantScript1;
    PlantScript plantScript2;
    InventoryPickup inventory;
    PlayerMovement playerMovement;

    void Start()
    {
        menu.SetActive(false);
        inventory = player.GetComponent<InventoryPickup>();
        playerMovement = player.GetComponent<PlayerMovement>();
        plantScript1 = plant1.GetComponent<PlantScript>();
        plantScript2 = plant2.GetComponent<PlantScript>();
        prevSpeed = playerMovement.moveSpeed;
    }

    private void Update()
    {
        currentPlant = inventory.currentPlant;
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
        instantiated = Instantiate(bushyPlant, currentPlant.transform.position, currentPlant.transform.rotation);
        Destroy(currentPlant);
        XButton();
    }

    public void ChoiceSelection2()
    {
        instantiated = Instantiate(foodPlant1, currentPlant.transform.position, currentPlant.transform.rotation);
        Destroy(currentPlant);
        XButton();
    }

    public void ChoiceSelection3()
    {
        instantiated = Instantiate(foodPlant2, currentPlant.transform.position, currentPlant.transform.rotation);
        Destroy(currentPlant);
        XButton();
    }

    public void ChoiceSelection4()
    {
        instantiated = Instantiate(aloeVera, currentPlant.transform.position, currentPlant.transform.rotation);
        Destroy(currentPlant);
        XButton();
    }
    public void ChoiceSelection5()
    {
        instantiated = Instantiate(jutePlant, currentPlant.transform.position, currentPlant.transform.rotation);
        Destroy(currentPlant);
        XButton();
    }
}
