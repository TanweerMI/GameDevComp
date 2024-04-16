using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTypes : MonoBehaviour
{
    public bool fruit1;
    public bool fruit2;
    public bool nitrogenExtractor;
    public bool transpirator;
    public bool backPack;
    public bool waterDrinkThingy;
    public bool ores;
    public bool fiber;

    public bool stackable;
    public bool placeable;
    public bool refresh;

    public GameObject item;
    public WeatherAffecting weather;
    public BedSleepScript bedSleep;

    public void Start()
    {
        bedSleep = FindAnyObjectByType<BedSleepScript>();
        refresh = true;
    }

    private void Update()
    {
        weather = FindAnyObjectByType<WeatherAffecting>();
        if (bedSleep.hasSlept == true)
        {
            refresh = true;
        }
    }

    public void Condenser()
    {
        if (gameObject.tag == "Placed" && refresh)
        {
            weather.thirstBar.BarValue += 15;
            refresh = false;
        }
    }

    public void Wheat()
    {
        weather.hungerBar.BarValue += 25;
        Destroy(gameObject);
    }

    public void Fruit()
    {
        weather.hungerBar.BarValue += 15;
        weather.thirstBar.BarValue += 10;
        Destroy(gameObject);

    }
}
