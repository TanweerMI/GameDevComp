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
    //public float textSpeed = 1.5f;

    public bool enabled;
    public bool over;
    public Canvas dialogueCanvas;

    int index;

    // Start is called before the first frame update
    void Start() {
        
        enabled = true;
        textComponent.text = string.Empty;

        // if (enabled) {
        startDialouge();
        Debug.Log(lines);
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
        gameObject.SetActive(true);
        dialogueCanvas.gameObject.SetActive(true);
	}

    public void disable() {
        enabled = false;
        gameObject.SetActive(false);
        dialogueCanvas.gameObject.SetActive(false);
        //this.enabled = false;

    }

    public void startDialouge() {
        index = 0;

        textComponent.text = string.Empty;
        Debug.Log(textComponent.text);
        StartCoroutine(typeLine());
	}

    IEnumerator typeLine() {
        //type char 1 by 1
        foreach (char c in lines[index].ToCharArray()) {
            
            textComponent.text += c;
            //Debug.Log(c);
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
            textComponent.text = string.Empty;
            disable();
            over = true;
            //diables itself after everything is done
            
            
            /*gameObject.SetActive(false);
            enabled = false;
            dialogueCanvas.gameObject.SetActive(false);
            */
		}
        
	}
    
}
