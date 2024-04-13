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
        for (int i = 0; i < inventory.slots.Length; i++)
        {
            if (inventory.slots[i] != null && inventory.slots[i].GetComponentInChildren<ItemTypes>().ores)
            {
                int childCount = inventory.slots[i].transform.childCount;
                oreCount += childCount;
            }
            else if (inventory.slots[i] != null && inventory.slots[i].GetComponentInChildren<ItemTypes>().fiber)
            {
                int childCount = inventory.slots[i].transform.childCount;
                fiberCount += childCount;
            }
        }
    }
}
