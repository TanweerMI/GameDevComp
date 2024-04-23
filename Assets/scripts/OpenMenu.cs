using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenMenu : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public Inventory inventory;
    public CraftingMatCheck craftingMat;
    public WeatherAffecting weather;

    public float prevSpeed;
    public GameObject minimap;
    public GameObject crafterMenu;
    public Transform crafterPos;
    public GameObject condenser;
    //oxygen upgrades

    void Start()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        inventory = FindAnyObjectByType<Inventory>();
        craftingMat = FindAnyObjectByType<CraftingMatCheck>();
        weather = FindAnyObjectByType<WeatherAffecting>();
        prevSpeed = playerMovement.moveSpeed;
        crafterMenu.SetActive(false);
        minimap.gameObject.SetActive(false);
    }


    public void PlayerInteract()
    {
        crafterMenu.SetActive(true);
        playerMovement.moveSpeed = 0;
    }


    public void Choice1()
    {
        if (craftingMat.oreCount >= 2) 
        {
            //show location of supplies
            minimap.gameObject.SetActive(true);
            craftingMat.DeleteOres(2,0);
            crafterMenu.SetActive(false);
            playerMovement.moveSpeed = prevSpeed;
        }
    }

    public void Choice2()
    {
        if (craftingMat.fiberCount >= 4 && craftingMat.oreCount >= 1)
        {
            //upgrade backpack size
            inventory.SlotUpgrade();
            craftingMat.DeleteOres(1,4);
            crafterMenu.SetActive(false);
            playerMovement.moveSpeed = prevSpeed;
        }
    }
    public void Choice3()
    {
        if(craftingMat.fiberCount >= 2 && craftingMat.oreCount >= 6)
        {
            Vector2 objectPos = new Vector2(crafterPos.position.x - 1.17f, crafterPos.position.y);
            Instantiate(condenser, objectPos, Quaternion.identity);
            craftingMat.DeleteOres(6,2);
            crafterMenu.SetActive(false);
            playerMovement.moveSpeed = prevSpeed;
        }
    }

    public void Choice4()
    {
        if (craftingMat.oreCount >= 10)
        {
            //upgrade oxygen size
            weather.norOxyDecRate = 2;
            weather.coldOxyDecRate = 3.2f;
            craftingMat.DeleteOres(10,0);
            crafterMenu.SetActive(false);
            playerMovement.moveSpeed = prevSpeed;
        }
    }

    public void XButton()
    {
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }
}
