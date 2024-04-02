using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantMenu : MonoBehaviour
{
    public GameObject menu;
    public GameObject player;
    public float prevSpeed;
    PlayerMovement playerMovement;

    void Start()
    {
        menu.SetActive(false);
        playerMovement = player.GetComponent<PlayerMovement>();
        prevSpeed = playerMovement.moveSpeed;
    }

    public void OnButtonPress()
    {
        menu.SetActive(true);
        playerMovement.moveSpeed = 0f;
    }

    public void XButton()
    {
        menu.SetActive(false);
        playerMovement.moveSpeed = prevSpeed;
    }
}
