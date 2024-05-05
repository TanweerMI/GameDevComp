using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPole : MonoBehaviour
{
    public GameObject[] shining;
    public PlayerMovement player;

    public bool brokeDown;
    public float prevSpeed;
    public int selection1;
    public int selection2;
    public int selection3;
    public int selection4;
    public int button;
    public int counter;
    public bool correct;
    public bool displaying;
    void Start()
    {
        gameObject.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
        prevSpeed = player.moveSpeed;
    }

    public void ActivateMenu()
    {
        if (brokeDown)
        {
            player.moveSpeed = 0;
            gameObject.SetActive(true);
            foreach (GameObject item in shining)
            {
                item.SetActive(false);
            }
            StartCoroutine(ButtonSelect());
        }
    }

    IEnumerator ButtonSelect()
    {
        displaying = true;
        float option = Random.Range(0f, 9f);
        selection1 = Mathf.CeilToInt(option);
        shining[selection1-1].SetActive(true);
        yield return new WaitForSeconds(0.3f);
        shining[selection1-1].SetActive(false);
        yield return new WaitForSeconds(0.3f);
        option = Random.Range(0f, 9f);
        selection2 = Mathf.CeilToInt(option);
        shining[selection2 - 1].SetActive(true);
        yield return new WaitForSeconds(0.3f);
        shining[selection2 - 1].SetActive(false);
        yield return new WaitForSeconds(0.3f);
        option = Random.Range(0f, 9f);
        selection3 = Mathf.CeilToInt(option);
        shining[selection3 - 1].SetActive(true);
        yield return new WaitForSeconds(0.3f);
        shining[selection3 - 1].SetActive(false);
        yield return new WaitForSeconds(0.3f);
        option = Random.Range(0f, 9f);
        selection4 = Mathf.CeilToInt(option);
        shining[selection4 - 1].SetActive(true);
        yield return new WaitForSeconds(0.3f);
        shining[selection4 - 1].SetActive(false);
        displaying = false;
    }

    public void Button1()
    {
        if (!displaying)
        {
            button = 1;
            Check();
        }
    }
    public void Button2()
    {
        if (!displaying)
        {
            button = 2;
            Check();
        }
    }
    public void Button3()
    {
        if (!displaying)
        {
            button = 3;
            Check();
        }
    }
    public void Button4()
    {
        if (!displaying)
        {
            button = 4;
            Check();
        }
    }
    public void Button5()
    {
        if (!displaying)
        {
            button = 5;
            Check();
        }
    }
    public void Button6()
    {
        if (!displaying)
        {
            button = 6;
            Check();
        }
    }
    public void Button7()
    {
        if (!displaying)
        {
            button = 7;
            Check();
        }
    }
    public void Button8()
    {
        if (!displaying)
        {
            button = 8;
            Check();
        }
    }
    public void Button9()
    {
        if (!displaying)
        {
            button = 9;
            Check();
        }
    }

    void Check()
    {
        correct = false;
        if(button == selection1)
        {
            correct = true;
            counter++;
            selection1 = 0;
        }
        else if (button == selection2)
        {
            correct = true;
            counter++;
            selection2= 0;
        }
        else if (button == selection3)
        {
            correct = true;
            counter++;
            selection3 = 0;
        }
        else if (button == selection4)
        {
            correct = true;
            counter++;
            selection4 = 0;
        }
        if (!correct)
        {
            counter = 0;
            StartCoroutine(ButtonSelect());
        }
        if (counter >= 4 && correct)
        {
            counter = 0;
            brokeDown = false;
            DeactivateMenu();
        }
    }

    public void DeactivateMenu()
    {
        player.moveSpeed = prevSpeed;
        gameObject.SetActive(false);
    }
}
