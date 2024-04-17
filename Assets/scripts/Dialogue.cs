using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class Dialogue : MonoBehaviour {

    //public string name;

    //dont need this, its just there otherwise unity wont let me do things
    //public string[] sentences; 



    
    public TextMeshProUGUI textComponent;
    [TextArea(3, 10)]
    public string[] lines;
    //public float textSpeed;

    public bool enabled;
    public Canvas dialogueCanvas;

    int index;

    // Start is called before the first frame update
    void Start() {
        textComponent.text = string.Empty;
        enabled = true;
        
        // if (enabled) {
        startDialouge();
        //
        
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

    public void enable() {
        enabled = true;
        dialogueCanvas.gameObject.SetActive(true);
	}

    public void disable() {
        enabled = false;
        dialogueCanvas.gameObject.SetActive(false);
    }

    public void startDialouge() {
        index = 0;

        StartCoroutine(typeLine());
	}

    IEnumerator typeLine() {
        //type char 1 by 1
        foreach (char c in lines[index].ToCharArray()) {
            textComponent.text += c;
            yield return null;
            //yield return new WaitForSeconds(textSpeed);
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
            dialogueCanvas.gameObject.SetActive(false);
		}
        
	}
    
}
