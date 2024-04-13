using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class CraftingMatCheck : MonoBehaviour
{
    public Inventory inventory;

    public int oreCount;
    public int fiberCount;

    void Start()
    {
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
        oreCount = 0;
        fiberCount = 0;
        for (int i = 0; i < inventory.slots.Length; i++)
        {
            if (inventory.slots[i] == null)
            {
                continue;
            }
            if (inventory.slots[i].GetComponentInChildren<ItemTypes>().ores)
            {
                int childCount = inventory.slots[i].transform.childCount;
                oreCount += childCount;
            }
            if (inventory.slots[i].GetComponentInChildren<ItemTypes>().fiber)
            {
                int childCount = inventory.slots[i].transform.childCount;
                fiberCount += childCount;
            }
        }
    }

    public void DeleteOres(int oreNumber, int fiberNum)
    {
        for (int i = 0; i < inventory.slots.Length; i++)
        {
            if (inventory.slots[i].GetComponentInChildren<ItemTypes>().ores)
            {
                foreach (Transform child in inventory.slots[i].transform)
                {
                    if (oreNumber != 0)
                    {
                        Destroy(child.gameObject);
                        oreNumber--;
                    }
                }
            }
            if(inventory.slots[i].GetComponentInChildren<ItemTypes>().fiber)
            {
                foreach (Transform child in inventory.slots[i].transform)
                {
                    if (fiberNum != 0)
                    {
                        Destroy(child.gameObject);
                        fiberNum--;
                    }
                }
            }
        }
    }
}
