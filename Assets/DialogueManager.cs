using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour {

	public TextMeshProUGUI dialogueText;

	public Queue<string> sentences;

	private void Start() {
		sentences = new Queue<string>();
	}

	public void startDialogue(Dialogue dialogee) {
		Debug.Log("start Convo with " + dialogee.name);

		sentences.Clear();

		foreach (string sentence in dialogee.sentences) {
			sentences.Enqueue(sentence);
		}
		displayNextSentence();
	}

	public void displayNextSentence() {
		if (sentences.Count == 0) {
			endDialogue();
			return;
		}

		string sentence = sentences.Dequeue();
		//Debug.Log(sentence);
		//dialogueText.text = sentence;
		StopAllCoroutines();
		StartCoroutine(typeSentence(sentence));
	}

	IEnumerator typeSentence(string sentence) {

		dialogueText.text = "";
		foreach (char letter in sentence.ToCharArray()) {

			dialogueText.text += letter;
			yield return null;
		}
	}

	public void endDialogue() {
		Debug.Log("end");
	}
	

}