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
    public OpenPole openPole;
    public disableOnStart disableOnStart;

    public float prevSpeed;
    public bool craftedMini;
    public GameObject minimap;
    public GameObject crafterMenu;
    public Transform crafterPos;
    public GameObject condenser;

    public AudioClip sfx;
    public AudioSource sfxSource;
    //oxygen upgrades

    void Start()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        inventory = FindAnyObjectByType<Inventory>();
        craftingMat = FindAnyObjectByType<CraftingMatCheck>();
        weather = FindAnyObjectByType<WeatherAffecting>();
        openPole = FindAnyObjectByType<OpenPole>();
        disableOnStart = FindAnyObjectByType<disableOnStart>();
        prevSpeed = playerMovement.moveSpeed;
        crafterMenu.SetActive(false);
        minimap.gameObject.SetActive(false);
    }


    public void PlayerInteract()
    {
        if (!openPole.brokeDown)
        {
            crafterMenu.SetActive(true);
            playerMovement.moveSpeed = 0;
        }
        else
        {
            disableOnStart.CrafterBroke();
        }
    }


    public void Choice1()
    {
        if (craftingMat.oreCount >= 2) 
        {
            //show location of supplies
            minimap.gameObject.SetActive(true);
            craftedMini = true;
            sfxSource.clip = sfx;
            sfxSource.Play();
            XButton();
            craftingMat.DeleteOres(2, 0);
        }
    }

    public void Choice2()
    {
        if (craftingMat.fiberCount >= 3 && craftingMat.oreCount >= 1)
        {
            //upgrade backpack size
            inventory.SlotUpgrade();
            sfxSource.clip = sfx;
            sfxSource.Play();
            XButton();
            craftingMat.DeleteOres(1, 3);
        }
    }
    public void Choice3()
    {
        if(craftingMat.fiberCount >= 2 && craftingMat.oreCount >= 6)
        {
            Vector2 objectPos = new Vector2(crafterPos.position.x - 1.17f, crafterPos.position.y);
            Instantiate(condenser, objectPos, Quaternion.identity);
            sfxSource.clip = sfx;
            sfxSource.Play();
            XButton();
            craftingMat.DeleteOres(6, 2);
        }
    }

    public void Choice4()
    {
        if (craftingMat.oreCount >= 10)
        {
            //upgrade oxygen size
            weather.norOxyDecRate = 1.7f;
            weather.coldOxyDecRate = 3.2f;
            sfxSource.clip = sfx;
            sfxSource.Play();
            XButton();
            craftingMat.DeleteOres(10, 0);
        }
    }

    public void XButton()
    {
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }
}
