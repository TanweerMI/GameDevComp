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

    public GameObject item;
    public WeatherAffecting weather;

    private void Update()
    {
        weather = FindAnyObjectByType<WeatherAffecting>();
    }

    public void Condenser()
    {
        if (gameObject.tag == "Placed")
        {
            weather.thirstBar.BarValue += 15;
        }
    }
}
