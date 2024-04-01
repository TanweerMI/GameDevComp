using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlantScript : MonoBehaviour
{
    public GameObject option;

    // Start is called before the first frame update
    void Start()
    {
        option.SetActive(false);
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D player)
    {
        if (player.gameObject.tag == "Player")
        {
            option.SetActive(true);
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        option.SetActive(false);
    }

}
