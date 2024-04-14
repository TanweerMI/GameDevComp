using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrownPlantsScript : MonoBehaviour
{
    public WeatherAffecting weather;
    public BedSleepScript bedSleep;
    public GameObject fiberObj;
    public GameObject orangeObj;
    public GameObject wheatObj;

    private void Start()
    {
        weather = FindAnyObjectByType<WeatherAffecting>();
        bedSleep = FindAnyObjectByType<BedSleepScript>();
    }

    public void Aloe()
    {
        if (bedSleep.refresh)
        {
            weather.healthBar.BarValue += 20;
            bedSleep.refresh = false;
        }
    }

    public void Fiber() 
    {
        if (bedSleep.refresh)
        {
            Vector2 plantPos = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y + 1.2f);
            Instantiate(fiberObj, plantPos, Quaternion.identity);
            bedSleep.refresh = false;
        }
    }

    public void Orange()
    {
        if (bedSleep.refresh)
        {
            Vector2 plantPos = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y + 1.2f);
            Instantiate(orangeObj, plantPos, Quaternion.identity);
            bedSleep.refresh = false;
        }
    }

    public void Wheat()
    {
        if (bedSleep.refresh)
        {
            Vector2 plantPos = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y + 1.2f);
            Instantiate(wheatObj, plantPos, Quaternion.identity);
            bedSleep.refresh = false;
        }
    }

    public void Lettuce()
    {
        if (bedSleep.refresh)
        {
            weather.thirstBar.BarValue += 15;
            bedSleep.refresh = false;
        }
    }
}