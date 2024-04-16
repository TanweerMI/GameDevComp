using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootManager : MonoBehaviour {

    public GameObject[] loot;
    public PlayerMovement player;


    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
    }

    public void DropOne() {
        Instantiate(loot[0], player.rb.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void DropTwo() {
        Instantiate(loot[1], player.rb.transform.position, Quaternion.identity);
        Instantiate(loot[1], player.rb.transform.position, Quaternion.identity);
        Instantiate(loot[1], player.rb.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void DropThree() {
        Instantiate(loot[2], player.rb.transform.position, Quaternion.identity);
        Instantiate(loot[2], player.rb.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void DropFour() {
        Instantiate(loot[3], player.rb.transform.position, Quaternion.identity);
        Instantiate(loot[3], player.rb.transform.position, Quaternion.identity);
        Instantiate(loot[3], player.rb.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
