using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    public GameObject item;
    public PlayerMovement player;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
    }

    public void SpawnDroppedItem()
    {
        Vector2 playerPos = new Vector2(player.rb.transform.position.x, player.rb.transform.position.y + 1.2f);
        Instantiate(item, playerPos, Quaternion.identity);
    }
}
