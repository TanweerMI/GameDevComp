using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueBaseTrigger : MonoBehaviour {


	//put this script in base, drag and drop the base gameobject 
	public bool exited = false;
	public bool enabled = true;
	public bool doneInteraction = false;
	public float currentDuration = 3f;
	public GameObject baseDialogue; //drag and drop the base dialogue
	public Dialogue dialoguess;


	private void Start() {
		dialoguess = baseDialogue.GetComponent<Dialogue>();
		//dialoguess.disable();
	}

	private void OnTriggerExit2D(Collider2D collision) {
		exited = true;
	}

	private void OnTriggerEnter2D(Collider2D collision) {
		if (exited && !doneInteraction && (collision.gameObject.GetComponent<Inventory>().slots[0].GetComponentInChildren<ItemTypes>().waterDrinkThingy || collision.gameObject.GetComponent<Inventory>().slots[1].GetComponentInChildren<ItemTypes>().waterDrinkThingy || collision.gameObject.GetComponent<Inventory>().slots[2].GetComponentInChildren<ItemTypes>().waterDrinkThingy)) {
			dialoguess.enable();
			//baseDialogue.gameObject.SetActive(true); //base game object enabled for dialogue
			dialoguess.gameObject.SetActive(true);
			dialoguess.startDialouge();

			currentDuration -= Time.deltaTime;

			exited = false;
			//	baseDialogue.SetActive(false);

			doneInteraction = true;

			/*if (dialoguess.over) {
				Destroy(baseDialogue);
			}
			*/
		}

		//disableScript();
		//dialoguess.disable();

		//Destroy(baseDialogue);



		//dialoguess.disable();

		//dialoguess.disable(); //dont need to do this because it automatically disables?

		//baseDialogue.SetActive(false); //put it back to false, or this is already done in the other script, check again
		//dialoguess.disable(); //disable script, enable it from the other script each time because it anyways disables itself(this does nothing but looks cool)
		//dialoguess.dialogueCanvas.gameObject.SetActive(false); //canvas

	}

}
