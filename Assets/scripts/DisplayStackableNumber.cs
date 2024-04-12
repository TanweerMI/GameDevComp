using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DisplayStackableNumber : MonoBehaviour {
    // Start is called before the first frame update
    public GameObject[] slots = new GameObject[3];
    public TextMeshProUGUI[] slotTexts = new TextMeshProUGUI[3];


    void Start() {

    }

	private void Update() {
        for (int i = 0; i < slots.Length; i++) {
            if (slots[i] != null && slotTexts[i] != null) {
                int childCount = slots[i].transform.childCount;
                slotTexts[i].text = childCount.ToString();
            }
        }
    }
}
