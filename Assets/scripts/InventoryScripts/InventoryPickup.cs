using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPickup : MonoBehaviour
{
    private Inventory inventory;
    public GameObject fruitButton1;
    public GameObject fruitButton2;
    public GameObject nitrogenButton;
    public KeyCode keycode;
    public bool sameLoop = false;

    private void Start()
    {
        inventory = GetComponent<Inventory>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Placeable"))
        {
            for (int i = 0; i< inventory.slots.Length; i++)
            {
                if (inventory.isFull[i] == false)
                {
                    //item can be added to inventory
                    inventory.isFull[i] = true;
                    Instantiate(nitrogenButton, inventory.slots[i].transform, false);
                    Destroy(other.gameObject);
                    break;
                }
            }
        }
        if (other.CompareTag("Stackable") && other.GetComponent<ItemTypes>().fruit1 == true)
        {
            for (int i = 0; i < inventory.slots.Length; i++)
            {
                if (inventory.isFull[i] == false)
                {
                    inventory.isFull[i] = true;
                    Instantiate(fruitButton1, inventory.slots[i].transform, false);
                    sameLoop = true;
                    Destroy(other.gameObject);
                    break;
                }
                else if (sameLoop == false && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().fruit1 == true)
                {
                    Instantiate(fruitButton1, inventory.slots[i].transform, false);
                    Destroy(other.gameObject);
                    break;
                }
                if (sameLoop == true)
                {
                    break;
                }
                //set sameLoop to true or something
            }
        }
        if (other.CompareTag("Stackable") && other.GetComponent<ItemTypes>().fruit2 == true)
        {
            for (int i = 0; i < inventory.slots.Length; i++)
            {
                sameLoop = false;
                if (inventory.isFull[i] == false)
                {
                    inventory.isFull[i] = true;
                    Instantiate(fruitButton2, inventory.slots[i].transform, false);
                    sameLoop = true;
                    Destroy(other.gameObject);
                    break;
                }
                else if (sameLoop == false && inventory.isFull[i] == true && inventory.slots[i].transform.childCount <= 2 && inventory.slots[i].GetComponentInChildren<ItemTypes>().fruit2 == true)
                {
                    Instantiate(fruitButton2, inventory.slots[i].transform, false);
                    Destroy(other.gameObject);
                    break;
                }
                if (sameLoop == true)
                {
                    break;
                }
            }
        }
    }
}
