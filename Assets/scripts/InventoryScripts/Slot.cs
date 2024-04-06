using System.Collections;
using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

public class Slot : MonoBehaviour
{
    public Inventory inventory;
    public int i;

    private void Update()
    {
        if (transform.childCount <= 0)
        {
            inventory.isFull[i] = false;
        }
    }

    public void DropItem()
    {
        foreach (Transform child in transform)
        {

            child.GetComponent<SpawnScript>().SpawnDroppedItem();
            Destroy(child.gameObject);
        }

    }
}
