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
    public bool isWilted;
    public bool hasSlept;


    private void Start()
    {
        bedSleep = FindAnyObjectByType<BedSleepScript>();
    }

    void Update()
    {
        if (isInRange)
        {
            if (Input.GetKeyDown(interactKey))
            {
                interactAction.Invoke();
            }
        }
        if (bedSleep.isSleeping)
        {
            if (!isWatered)
            {
                isWilted = true;
            }

            if (gameObject.tag == "Bushy")
            {
                if (gCount == 0 && isWatered)
                {
                    gCount++;
                    plantGrowth.BushyS();
                }
                if (gCount == 1 && isWatered)
                {
                    gCount++;
                    plantGrowth.BushyG();
                }
                if (isWilted && !isWatered)
                {
                    plantGrowth.BushyW();
                }
                if (gCount == 1 && isWilted && isWatered)
                {
                    plantGrowth.BushyS();
                }
                if (gCount == 2 && isWilted && isWatered)
                {
                    plantGrowth.BushyG();
                }
            }

            if (gameObject.tag == "Fiber")
            {
                if (gCount == 0 && isWatered)
                {
                    gCount++;
                    plantGrowth.FiberS();
                }
                if (gCount == 1 && isWatered)
                {
                    gCount++;
                    plantGrowth.FiberG();
                }
                if (isWilted && !isWatered)
                {
                    plantGrowth.FiberW();
                }
                if (gCount == 1 && isWilted && isWatered)
                {
                    plantGrowth.FiberS();
                    isWilted = false;
                }
                if (gCount == 2 && isWilted && isWatered)
                {
                    plantGrowth.FiberG();
                    isWilted = false;
                }
            }

            if (gameObject.tag == "Fruit")
            {
                if (gCount == 0 && isWatered)
                {
                    gCount++;
                    plantGrowth.FruitS();
                }
                if (gCount == 1 && isWatered)
                {
                    gCount++;
                    plantGrowth.FruitG();
                }
                if (isWilted && !isWatered)
                {
                    plantGrowth.FruitW();
                }
                if (gCount == 1 && isWilted && isWatered)
                {
                    plantGrowth.FruitS();
                    isWilted = false;
                }
                if (gCount == 2 && isWilted && isWatered)
                {
                    plantGrowth.FruitG();
                    isWilted = false;
                }
            }

            isWatered = false;
            //add growth here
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

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = false;
            currentPlant = null;
        }
    }
}
