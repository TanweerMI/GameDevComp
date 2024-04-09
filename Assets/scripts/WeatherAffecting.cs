using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class WeatherAffecting : MonoBehaviour {

    [Header("SCRIPTS")]
    public postProcessCameraController pVol;


    
    private void OnTriggerExit2D(Collider2D collision) {
		if (collision.tag == "Player") {

            if (pVol.isCold) {
                Debug.Log("COLD"); ;

                //decrease the oxygen bar
			}
            else if (pVol.isHot) {
                Debug.Log("HOT");

                //decrease the thirst bar 
			}

            
            
		}
	}

    // Update is called once per frame
    void Update() {
        if (pVol == null) {
            pVol = FindObjectOfType<postProcessCameraController>();
        }
    }
}
