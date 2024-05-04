using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPole : MonoBehaviour
{
    public GameObject[] shining;
    public PlayerMovement player;

    public float prevSpeed;
    public int selection1;
    public int selection2;
    public int selection3;
    public int selection4;
    void Start()
    {
        gameObject.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
        prevSpeed = player.moveSpeed;
    }

    public void ActivateMenu()
    {
        player.moveSpeed = 0;
        gameObject.SetActive(true);
        foreach (GameObject item in shining)
        {
            item.SetActive(false);
        }
        StartCoroutine(ButtonSelect());
    }

    IEnumerator ButtonSelect()
    {
        float option = Random.Range(0f, 9f);
        selection1 = Mathf.CeilToInt(option);
        shining[selection1-1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        shining[selection1-1].SetActive(false);
        yield return new WaitForSeconds(0.5f);
        option = Random.Range(0f, 9f);
        selection2 = Mathf.CeilToInt(option);
        shining[selection2 - 1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        shining[selection2 - 1].SetActive(false);
        yield return new WaitForSeconds(0.5f);
        option = Random.Range(0f, 9f);
        selection3 = Mathf.CeilToInt(option);
        shining[selection3 - 1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        shining[selection3 - 1].SetActive(false);
        yield return new WaitForSeconds(0.5f);
        option = Random.Range(0f, 9f);
        selection4 = Mathf.CeilToInt(option);
        shining[selection4 - 1].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        shining[selection4 - 1].SetActive(false);
    }

    public void DeactivateMenu()
    {
        player.moveSpeed = prevSpeed;
        gameObject.SetActive(false);
    }
}
