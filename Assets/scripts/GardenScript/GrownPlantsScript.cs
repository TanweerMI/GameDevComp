using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrownPlantsScript : MonoBehaviour
{
    public WeatherAffecting weather;
    public BedSleepScript bedSleep;
    public PlayerMovement player;
    public GameObject fiberObj;
    public GameObject orangeObj;
    public GameObject wheatObj;
    public bool refresh;

    private void Start()
    {
        weather = FindAnyObjectByType<WeatherAffecting>();
        bedSleep = FindAnyObjectByType<BedSleepScript>();
        refresh = true;
    }

    public void Update()
    {
        player = FindAnyObjectByType<PlayerMovement>();

        if (bedSleep.hasSlept == true)
        {
            refresh = true;
        }
    }

    public void Aloe()
    {
        if (refresh)
        {
            weather.healthBar.BarValue += 20;
            refresh = false;
        }
    }

    public void Fiber() 
    {
        if (refresh)
        {
            Vector2 plantPos = new Vector2(player.rb.transform.position.x, player.rb.transform.position.y);
            Instantiate(fiberObj, plantPos, Quaternion.identity);
            refresh = false;
        }
    }

    public void Orange()
    {
        if (refresh)
        {
            Vector2 plantPos = new Vector2(player.rb.transform.position.x, player.rb.transform.position.y);
            Instantiate(orangeObj, plantPos, Quaternion.identity);
            refresh = false;
        }
    }

    public void Wheat()
    {
        if (refresh)
        {
            Vector2 plantPos = new Vector2(player.rb.transform.position.x, player.rb.transform.position.y);
            Instantiate(wheatObj, plantPos, Quaternion.identity);
            refresh = false;
        }
    }

    public void Lettuce()
    {
        if (refresh)
        {
            weather.thirstBar.BarValue += 15;
            refresh = false;
        }
    }
}