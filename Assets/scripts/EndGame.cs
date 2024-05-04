using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    public GameObject growth1;
    public GameObject growth2;

    public int plantCount;

    void Start()
    {
        growth1.SetActive(false);
        growth2.SetActive(false);
    }


    public void CheckGrowth()
    {
        plantCount = 0;
        GameObject[] aloePlant = GameObject.FindGameObjectsWithTag("Aloe");
        GameObject[] fiberPlant = GameObject.FindGameObjectsWithTag("Fiber");
        GameObject[] wheatPlant = GameObject.FindGameObjectsWithTag("Wheat");
        GameObject[] fruitPlant = GameObject.FindGameObjectsWithTag("Fruit");
        GameObject[] bushyPlant = GameObject.FindGameObjectsWithTag("Bushy");
        foreach (GameObject aloe in aloePlant)
        {
            if (aloe.GetComponent<PlantScript>().gCount == 2)
            {
                plantCount++;
            }
        }
        foreach (GameObject fiber in fiberPlant)
        {
            if (fiber.GetComponent<PlantScript>().gCount == 2)
            {
                plantCount++;
            }
        }
        foreach (GameObject wheat in wheatPlant)
        {
            if (wheat.GetComponent<PlantScript>().gCount == 2)
            {
                plantCount++;
            }
        }
        foreach (GameObject fruit in fruitPlant)
        {
            if (fruit.GetComponent<PlantScript>().gCount == 2)
            {
                plantCount++;
            }
        }
        foreach (GameObject bushy in bushyPlant)
        {
            if (bushy.GetComponent<PlantScript>().gCount == 2)
            {
                plantCount++;
            }
        }

        if (plantCount>=3 && plantCount < 5)
        {
            growth1.SetActive(true);
        }
        else if (plantCount >= 5)
        {
            growth2.SetActive(true);
        }
    }
}
