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
        hasSlept = bedSleep.hasSlept;
        if (isInRange)
        {
            if (Input.GetKeyDown(interactKey))
            {
                interactAction.Invoke();
            }
        }

        if (gameObject.tag == "Bushy")
        {
            if (gCount == 0 && isWatered && hasSlept)
            {
                plantGrowth.BushyS();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 1 && isWatered && hasSlept)
            {
                plantGrowth.BushyG();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 2 && hasSlept && !isWatered)
            {
                plantGrowth.BushyW();
                hasSlept = false;
            }
            else if (gCount == 3 && hasSlept && isWatered)
            {
                plantGrowth.BushyG();
                isWatered = false;
                hasSlept = false;
            }
        }

        if (gameObject.tag == "Fiber")
        {
            if (gCount == 0 && isWatered && hasSlept)
            {
                plantGrowth.FiberS();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 1 && isWatered && hasSlept)
            {
                plantGrowth.FiberG();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 2 && hasSlept && !isWatered)
            {
                plantGrowth.FiberW();
                hasSlept = false;
            }
            else if (gCount == 3 && hasSlept && isWatered)
            {
                plantGrowth.FiberG();
                isWatered = false;
                hasSlept = false;
            }
        }

        if (gameObject.tag == "Fruit")
        {
            if (gCount == 0 && isWatered && hasSlept)
            {
                plantGrowth.FruitS();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 1 && isWatered && hasSlept)
            {
                plantGrowth.FruitG();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 2 && hasSlept && !isWatered)
            {
                plantGrowth.FruitW();
                hasSlept = false;
            }
            else if (gCount == 3 && hasSlept && isWatered)
            {
                plantGrowth.FruitG();
                isWatered = false;
                hasSlept = false;
            }
        }

        if (gameObject.tag == "Wheat")
        {
            if (gCount == 0 && isWatered && hasSlept)
            {
                plantGrowth.WheatS();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 1 && isWatered && hasSlept)
            {
                plantGrowth.WheatG();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 2 && hasSlept && !isWatered)
            {
                plantGrowth.WheatW();
                hasSlept = false;
            }
            else if (gCount == 3 && hasSlept && isWatered)
            {
                plantGrowth.WheatG();
                isWatered = false;
                hasSlept = false;
            }
        }

        if (gameObject.tag == "Aloe")
        {
            if (gCount == 0 && isWatered && hasSlept)
            {
                plantGrowth.AloeS();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 1 && isWatered && hasSlept)
            {
                plantGrowth.AloeG();
                isWatered = false;
                hasSlept = false;
            }
            else if (gCount == 2 && hasSlept && !isWatered)
            {
                plantGrowth.AloeW();
                hasSlept = false;
            }
            else if (gCount == 3 && hasSlept && isWatered)
            {
                plantGrowth.AloeG();
                isWatered = false;
                hasSlept = false;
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

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = false;
            currentPlant = null;
        }
    }
}
