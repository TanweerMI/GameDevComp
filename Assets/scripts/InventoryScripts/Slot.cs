using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slot : MonoBehaviour
{
    public Inventory inventory;
    public int i;

    private void Update()
    {
        if (transform.childCount <= 1)
        {
            inventory.isFull[i] = false;
        }
    }

    public void DropItem()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Consumable"))
            {
                child.GetComponent<SpawnScript>().SpawnDroppedItem();
                GameObject.Destroy(child.gameObject);
            }
        }
    }
}
