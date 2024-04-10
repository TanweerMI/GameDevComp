using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenMenu : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public float prevSpeed;
    public GameObject crafterMenu;
    public Transform crafterPos;
    public GameObject condenser;
    //oxygen upgrades

    void Start()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        prevSpeed = playerMovement.moveSpeed;
        crafterMenu.SetActive(false);
    }


    public void PlayerInteract()
    {
        crafterMenu.SetActive(true);
        playerMovement.moveSpeed = 0;
    }


    public void Choice1()
    {
        //show location of supplies
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }

    public void Choice2()
    {

        //upgrade backpack size
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }
    public void Choice3()
    {

        Vector2 objectPos = new Vector2(crafterPos.position.x - 1.17f, crafterPos.position.y);
        Instantiate(condenser, objectPos, Quaternion.identity);
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }

    public void Choice4()
    {
        //upgrade oxygen size
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }

    public void XButton()
    {
        crafterMenu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }
}
