using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlantGrowthLogic : MonoBehaviour
{
    public GameObject[] Bushy;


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

    }

    public void FiberG()
    {

    }

    public void FiberW()
    {

    }

    public void FruitS()
    {

    }

    public void FruitG()
    {

    }

    public void FruitW()
    {

    }

    public void WheatS()
    {

    }

    public void WheatG()
    {

    }

    public void WheatW()
    {

    }

    public void AloeS()
    {

    }

    public void AloeG()
    {

    }

    public void AloeW()
    {

    }
}
