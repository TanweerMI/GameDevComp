using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueBaseTrigger : MonoBehaviour {
	
    // Start is called before the first frame update

    public bool exited = false;
    public bool enabled = true;
    public GameObject baseDialogue; //drag and drop the base dialogue
	public Dialogue dialoguess;

	private void Start() {
		dialoguess = baseDialogue.GetComponent<Dialogue>();
	}

	private void OnTriggerExit2D(Collider2D collision) {
		if (collision.tag == "Player") {
			exited = true;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision) {
		if (exited) {
			dialoguess.enable();
			baseDialogue.gameObject.SetActive(true); //base game object enabled for dialogue

			if (collision.tag == "Player") {
				dialoguess.startDialouge();
			}
		}
			baseDialogue.SetActive(false); //put it back to false, or this is already done in the other script, check again
			dialoguess.disable(); //disable script, enable it from the other script each time because it anyways disables itself(this does nothing but looks cool)
			dialoguess.dialogueCanvas.gameObject.SetActive(false); //canvas
		
	}
	
}
