using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Dialogue : MonoBehaviour {

    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    public bool enabled;

    int index;

    // Start is called before the first frame update
    void Start() {
        textComponent.text = string.Empty;
        startDialouge();
        enabled = true;
    }

    // Update is called once per frame
    void Update() {
        //THIS IS FOR MOUSE, LEFT CLICK MEANS CONTINUE
        if (Input.GetMouseButtonDown(0)) {
            if (textComponent.text == lines[index]) {
                nextLine();
			} 
            else {
                StopAllCoroutines();
                textComponent.text = lines[index];
			}

		}
    }

    void startDialouge() {
        index = 0;

        StartCoroutine(typeLine());
	}

    IEnumerator typeLine() {
        //type char 1 by 1
        foreach (char c in lines[index].ToCharArray()) {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
		}
	}

    void nextLine() {
        if (index < lines.Length - 1) {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(typeLine());
		}

        else {
            gameObject.SetActive(false);
            enabled = false;
		}
	}
}
