using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class WeatherAffecting : MonoBehaviour {

    public postProcessCameraController postProcessVolume;

    private void OnTriggerExit2D(Collider2D collision) {
		if (collision.tag == "Player") {

            if (postProcessVolume.masterPostVolume.CompareTag("cold")) {
                Debug.Log("COLD TAGGED");

                //cold logic
			} 
            else if (postProcessVolume.masterPostVolume.CompareTag("hot")) {
				Debug.Log("HOT TAGGED");

                //hot logic

			}
            
		}
	}

	// Start is called before the first frame update
	void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        if (postProcessVolume == null) {
            postProcessVolume = FindObjectOfType<postProcessCameraController>();
		}
    }
}
