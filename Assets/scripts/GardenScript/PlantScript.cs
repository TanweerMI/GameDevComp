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
    public GameObject targetPlant;
    public BedSleepScript bedSleep;
    public PlantGrowthLogic plantGrowth;

    public int gCount;
    public bool isWatered;
    public bool hasSlept;
    public bool isWilted;


    private void Start()
    {
        bedSleep = FindAnyObjectByType<BedSleepScript>();
    }

    void Update()
    {
        targetPlant = gameObject;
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
                else if (gCount == 2 && isWilted)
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
                else if (gCount == 2 && isWilted)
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
                else if (gCount == 2 && isWilted)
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
                else if (gCount == 2 && isWilted)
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
                else if (gCount == 2 && isWilted)
                {
                    plantGrowth.AloeW();
                }
                else if (gCount == 3 && isWatered)
                {
                    plantGrowth.AloeG();
                    isWatered = false;
                }
            if (!isWatered)
            {
                    isWilted = true;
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
