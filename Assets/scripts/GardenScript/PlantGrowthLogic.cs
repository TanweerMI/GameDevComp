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

    public void BushyS()
    {
        Instantiate(Bushy[1], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void BushyG()
    {
        Instantiate(Bushy[2], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void BushyW()
    {
        Instantiate(Bushy[3], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FiberS()
    {
        Instantiate(Fiber[1], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FiberG()
    {
        Instantiate(Fiber[2], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FiberW()
    {
        Instantiate(Fiber[3], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FruitS()
    {
        Instantiate(Fruit[1], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FruitG()
    {
        Instantiate(Fruit[2], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void FruitW()
    {
        Instantiate(Fruit[3], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void WheatS()
    {
        Instantiate(Wheat[1], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void WheatG()
    {
        Instantiate(Wheat[2], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void WheatW()
    {
        Instantiate(Wheat[3], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void AloeS()
    {
        Instantiate(Aloe[1], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void AloeG()
    {
        Instantiate(Aloe[2], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void AloeW()
    {
        Instantiate(Aloe[3], gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
