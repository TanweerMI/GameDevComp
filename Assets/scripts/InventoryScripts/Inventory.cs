using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public bool[] isFull;
    public GameObject[] slots;
    public GameObject[] hiddenObjs;

    private void Start()
    {
        for (int i = 0; i < hiddenObjs.Length; i++)
        {
            hiddenObjs[i].SetActive(false);
        }
        isFull[3] = true;
        isFull[4] = true;
    }

    public void SlotUpgrade()
    {
        for(int i = 0;i < hiddenObjs.Length;i++)
        {
            hiddenObjs[i].SetActive(true);
        }
        isFull[3] = false;
        isFull[4] = false;
    }
}
