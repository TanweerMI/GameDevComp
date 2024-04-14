using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlantGrowthLogic : MonoBehaviour
{
    public GameObject[] Bushy;
    public GameObject[] Fiber;
    public GameObject[] Fruit;
    public GameObject[] Aloe;
    public GameObject[] Wheat;
    public PlantScript plantScript;

    private void Start()
    {
        plantScript = GetComponent<PlantScript>();
    }

    public void BushyS()
    {
        Instantiate(Bushy[1], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void BushyG()
    {
        Instantiate(Bushy[2], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void BushyW()
    {
        Instantiate(Bushy[3], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FiberS()
    {
        Instantiate(Fiber[1], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FiberG()
    {
        Instantiate(Fiber[2], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FiberW()
    {
        Instantiate(Fiber[3], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FruitS()
    {
        Instantiate(Fruit[1], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FruitG()
    {
        Instantiate(Fruit[2], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void FruitW()
    {
        Instantiate(Fruit[3], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void WheatS()
    {
        Instantiate(Wheat[1], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void WheatG()
    {
        Instantiate(Wheat[2], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void WheatW()
    {
        Instantiate(Wheat[3], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void AloeS()
    {
        Instantiate(Aloe[1], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void AloeG()
    {
        Instantiate(Aloe[2], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }

    public void AloeW()
    {
        Instantiate(Aloe[3], plantScript.currentPlant.transform.position, Quaternion.identity);
        Destroy(plantScript.currentPlant);
    }
}
