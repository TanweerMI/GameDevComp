using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NitrogenatorInteraction : MonoBehaviour {

    public InteractScript interaction;
    public InputManagerForPlacement inputManager;
    public PlacementSystem placingSystem;

    public bool isPlacingObject = false;

    // Start is called before the first frame update
    void Start() {
        if (interaction == null) {
            interaction = FindObjectOfType<InteractScript>();
        }
        if (placingSystem == null) {
            placingSystem = FindObjectOfType<PlacementSystem>();
		}
        if (inputManager == null) {
            inputManager = FindObjectOfType<InputManagerForPlacement>();
		}
        inputManager.gameObject.active = false;
        placingSystem.gameObject.active = false;
    }

    // Update is called once per frame
    void Update() {
        if (isPlacingObject) {
            inputManager.gameObject.active = true;
            placingSystem.gameObject.active = true;

            /*
            if (inputManager.placedCount <= 0) {

			} 
            */
		}
    }

    public void isPlacing() {
        isPlacingObject = true;
        inputManager.gameObject.active = true;
        placingSystem.gameObject.active = true;
    }
}
