using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootManager : MonoBehaviour {

    public GameObject[] loot;


    public void DropOne() {
        Instantiate(loot[0], transform.position, Quaternion.identity);
    }

    public void DropTwo() {
        Instantiate(loot[1], transform.position, Quaternion.identity);
    }

    public void DropThree() {
        Instantiate(loot[2], transform.position, Quaternion.identity);
    }

    public void DropFour() {
        Instantiate(loot[3], transform.position, Quaternion.identity);
    }
}
