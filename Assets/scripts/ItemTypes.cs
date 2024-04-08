using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTypes : MonoBehaviour
{
    public bool fruit1;
    public bool fruit2;
    public bool nitrogenExtractor;
    public bool transpirator;
    public bool backPack;
    public bool shovel;
    public bool waterDrinkThingy;

    public bool stackable;
    public bool placeable;

    public GameObject item;
    public PlayerMovement player;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
    }
}
