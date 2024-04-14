using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlantScript : MonoBehaviour
{
    public bool isInRange;
    public KeyCode interactKey;
    public UnityEvent interactAction;
    public GameObject currentPlant;
    public BedSleepScript bedSleep;
    public PlantGrowthLogic plantGrowth;

    public int gCount;
    public bool isWatered;
    public bool hasSlept;


    private void Start()
    {
        bedSleep = FindAnyObjectByType<BedSleepScript>();
    }

    void Update()
    {
        plantGrowth = GetComponent<PlantGrowthLogic>();
        if (isInRange)
        {
            if (Input.GetKeyDown(interactKey))
            {
                interactAction.Invoke();
            }
        }
        if (bedSleep.isSleeping)
        {
            if (gameObject.tag == "Bushy")
            {
                if (gCount == 0 && isWatered)
                {
                    plantGrowth.BushyS();
                    isWatered = false;
                }
                else if (gCount == 1 && isWatered)
                {
                    plantGrowth.BushyG();
                    isWatered = false;
                }
                else if (gCount == 2 && !isWatered)
                {
                    plantGrowth.BushyW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.BushyG();
                    isWatered = false;
                }
            }

            if (gameObject.tag == "Fiber")
            {
                if (gCount == 0 && isWatered)
                {
                    plantGrowth.FiberS();
                    isWatered = false;
                }
                else if (gCount == 1 && isWatered)
                {
                    plantGrowth.FiberG();
                    isWatered = false;
                }
                else if (gCount == 2 && !isWatered)
                {
                    plantGrowth.FiberW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.FiberG();
                    isWatered = false;
                }
            }

            if (gameObject.tag == "Fruit")
            {
                if (gCount == 0 && isWatered)
                {
                    plantGrowth.FruitS();
                    isWatered = false;
                }
                else if (gCount == 1 && isWatered)
                {
                    plantGrowth.FruitG();
                    isWatered = false;
                }
                else if (gCount == 2 && !isWatered)
                {
                    plantGrowth.FruitW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.FruitG();
                    isWatered = false;
                }
            }

            if (gameObject.tag == "Wheat")
            {
                if (gCount == 0 && isWatered)
                {
                    plantGrowth.WheatS();
                    isWatered = false;
                }
                else if (gCount == 1 && isWatered)
                {
                    plantGrowth.WheatG();
                    isWatered = false;
                }
                else if (gCount == 2 && !isWatered)
                {
                    plantGrowth.WheatW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.WheatG();
                    isWatered = false;
                }
            }

            if (gameObject.tag == "Aloe")
            {
                if (gCount == 0 && isWatered)
                {
                    plantGrowth.AloeS();
                    isWatered = false;
                }
                else if (gCount == 1 && isWatered)
                {
                    plantGrowth.AloeG();
                    isWatered = false;
                }
                else if (gCount == 2 && !isWatered)
                {
                    plantGrowth.AloeW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.AloeG();
                    isWatered = false;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = true;
            currentPlant = gameObject;
        }
    }
}
