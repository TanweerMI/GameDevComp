using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPickup : MonoBehaviour
{
    private Inventory inventory;
    public GameObject fruitButton1;
    public GameObject fruitButton2;
    public GameObject condenserButton;
    public GameObject waterDrinkButton;
    public GameObject oreButton;
    public GameObject fiberButton;
    public GameObject currentPlant;
    public Transform interactAvailable;
    public Transform interactWater;
    public disableOnStart disableOnStart;

    public KeyCode keycode;
    public int checking;
    public bool pressedKey;
    public bool picked;

    private void Start()
    {
        disableOnStart = FindAnyObjectByType<disableOnStart>();
        inventory = GetComponent<Inventory>();
        interactAvailable = gameObject.transform.GetChild(transform.childCount - 2);
        interactAvailable.gameObject.SetActive(false);
        interactWater = gameObject.transform.GetChild(transform.childCount - 1);
        interactWater.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(keycode))
        {
            pressedKey = true;
        }
        if (Input.GetKeyUp(keycode))
        {
            pressedKey = false;
        }
        checking = 0;
        interactAvailable.transform.rotation = Quaternion.identity;
        interactWater.transform.rotation = Quaternion.identity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if(other.CompareTag("plant") || other.CompareTag("Bushy") || other.CompareTag("Aloe") || other.CompareTag("Wheat") || other.CompareTag("Fruit") || other.CompareTag("Fiber"))
        {
            currentPlant = other.gameObject;
        }

        if ((other.CompareTag("Bushy") || other.CompareTag("Aloe") || other.CompareTag("Wheat") || other.CompareTag("Fruit") || other.CompareTag("Fiber")) && other.GetComponent<PlantScript>().isWatered == false)
        {
            //make seperate interactavailable for watering
            interactWater.gameObject.SetActive(true);
            interactAvailable.gameObject.SetActive(false);
        }
        else if ((other.CompareTag("Bushy") || other.CompareTag("Aloe") || other.CompareTag("Wheat") || other.CompareTag("Fruit") || other.CompareTag("Fiber")) && other.GetComponent<PlantScript>().isWatered && other.GetComponent<GrownPlantsScript>().refresh)
        {
            //make seperate interactavailable for watering
            interactWater.gameObject.SetActive(false);
            interactAvailable.gameObject.SetActive(true);
        }
        else
        {
            interactWater.gameObject.SetActive(false);
            interactAvailable.gameObject.SetActive(false);
        }
        if (other.CompareTag("plant") || other.CompareTag("Interactable") || (other.CompareTag("Placed") && other.GetComponent<ItemTypes>().refresh) || other.CompareTag("OreDest") || other.CompareTag("oasisDest"))
        {
            interactAvailable.gameObject.SetActive(true);
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("plant") || other.CompareTag("Bushy") || other.CompareTag("Aloe") || other.CompareTag("Wheat") || other.CompareTag("Fruit") || other.CompareTag("Fiber"))
        {
            currentPlant = null;
            interactAvailable.gameObject.SetActive(false);
            interactWater.gameObject.SetActive(false);
        }
        else if (other.CompareTag("Interactable") || other.CompareTag("Placed") || other.CompareTag("OreDest") || other.CompareTag("oasisDest"))
        {
            interactAvailable.gameObject.SetActive(false);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.GetComponent<ItemTypes>().waterDrinkThingy || other.GetComponent<ItemTypes>().ores || other.GetComponent<ItemTypes>().fiber || other.GetComponent<ItemTypes>().fruit1|| other.GetComponent<ItemTypes>().fruit2 || other.CompareTag("Placeable"))
        {
            interactAvailable.gameObject.SetActive(true);
        }
        else
        {
            interactAvailable.gameObject.SetActive(false);
        }
        if (pressedKey)
        {
            //NON STACKABLE OBJECTS
            if (other.CompareTag("Placeable"))
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        //item can be added to inventory
                        inventory.isFull[i] = true;
                        Instantiate(condenserButton, inventory.slots[i].transform, false);
                        Destroy(other.gameObject);
                        checking++;
                        break;
                    }
                }
            }


            //STACKABLE OBJECTS
            if (other.CompareTag("Stackable") && other.GetComponent<ItemTypes>().fruit1 == true)
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        inventory.isFull[i] = true;
                        Instantiate(fruitButton1, inventory.slots[i].transform, false);
                        checking++;
                        Destroy(other.gameObject);
                        break;
                    }
                    else if (checking == 0 && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().fruit1 == true)
                    {
                        Instantiate(fruitButton1, inventory.slots[i].transform, false);
                        Destroy(other.gameObject);
                        checking++;
                        break;
                    }
                }
            }


            if (other.CompareTag("Stackable") && other.GetComponent<ItemTypes>().fruit2 == true)
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        inventory.isFull[i] = true;
                        Instantiate(fruitButton2, inventory.slots[i].transform, false);
                        checking++;
                        Destroy(other.gameObject);
                        break;
                    }
                    else if (checking == 0 && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().fruit2 == true)
                    {
                        Instantiate(fruitButton2, inventory.slots[i].transform, false);
                        Destroy(other.gameObject);
                        checking++;
                        break;
                    }
                }
            }

            if (other.GetComponent<ItemTypes>().ores == true)
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        inventory.isFull[i] = true;
                        Instantiate(oreButton, inventory.slots[i].transform, false);
                        checking++;
                        Destroy(other.gameObject);
                        break;
                    }
                    else if (checking == 0 && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().ores == true)
                    {
                        Instantiate(oreButton, inventory.slots[i].transform, false);
                        Destroy(other.gameObject);
                        checking++;
                        break;
                    }
                }
            }

            if (other.GetComponent<ItemTypes>().fiber == true)
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        inventory.isFull[i] = true;
                        Instantiate(fiberButton, inventory.slots[i].transform, false);
                        checking++;
                        Destroy(other.gameObject);
                        break;
                    }
                    else if (checking == 0 && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().fiber == true)
                    {
                        Instantiate(fiberButton, inventory.slots[i].transform, false);
                        Destroy(other.gameObject);
                        checking++;
                        break;
                    }
                }
            }

            //water drink thingy
            if (other.GetComponent<ItemTypes>().waterDrinkThingy == true)
            {
                for (int i = 0; i < inventory.slots.Length; i++)
                {
                    if (checking == 0 && inventory.isFull[i] == false)
                    {
                        inventory.isFull[i] = true;
                        Instantiate(waterDrinkButton, inventory.slots[i].transform, false);
                        checking++;
                        Destroy(other.gameObject);
                        break;
                    }
                }
                if (!picked)
                {
                    disableOnStart.WaterPick();
                    picked = true;
                }
            }
        }
    }
}
