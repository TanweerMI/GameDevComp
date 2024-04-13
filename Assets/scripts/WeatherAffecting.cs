using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class WeatherAffecting : MonoBehaviour {

    
    public postProcessCameraController pVol;

    [Header("RATES")]
    public float oxyDecRate = 5f;
    public float thirstINDecRate = 1f;
    public float thirstOUTDecRate = 1f;
    public float hungerDecRate = 1.4f;
    public float healthDecRate = 1f;

    [Header("START VALS")]
    public float OxyStartVal = 100f;
    public float ThirstStartVal = 100f;
    public float HungerStartVal = 100f;
    public float HealthStartVal = 100f;

    [Header("Bars")]
    public ProgressBar thirstBar;
    public ProgressBar oxygenBar;
    public ProgressBar hungerBar;
    public ProgressBar healthBar;

    public bool isInCold;
    public bool isInHot;

    
    private void OnTriggerExit2D(Collider2D collision) {
		if (collision.tag == "Player") {

            if (pVol.isCold) {
                Debug.Log("COLD");

                isInCold = true;
                isInHot = false;

			}

            else if (pVol.isHot) {
                Debug.Log("HOT");

                isInCold = false;
                isInHot = true;

            }
            //normal weather
            else {
                isInCold = false;
                isInHot = false;
            }
            
		}
	}

	private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "Player") {
            isInHot = false;
            isInCold = false;
        }
    }

	private void Start() {
        thirstBar.BarValue = ThirstStartVal;
        oxygenBar.BarValue = OxyStartVal;
        healthBar.BarValue = HealthStartVal;
        hungerBar.BarValue = HungerStartVal;

	}

	// Update is called once per frame
	void Update() {
        if (pVol == null) {
            pVol = FindObjectOfType<postProcessCameraController>();
        }

        //OUTSIDE BASE
        if (isInCold) {
            //oxygen, hunger, thirst, thirstoutside
            oxygenBar.BarValue -= oxyDecRate * Time.deltaTime;
            hungerBar.BarValue -= hungerDecRate * Time.deltaTime;
            //thirstBar.BarValue -= thirstOUTDecRate * Time.deltaTime;
            //Debug.Log("Oxygen: " + oxygenBar.BarValue);
        }
        else if (isInHot) {
            //thirstbar 
            thirstBar.BarValue -= thirstOUTDecRate * Time.deltaTime;
            oxygenBar.BarValue -= oxyDecRate * Time.deltaTime;
            hungerBar.BarValue -= hungerDecRate * Time.deltaTime;
            //Debug.Log("Thirst: " + thirstBar.BarValue);
        }
        //INSIDE BASE
        else if (!isInHot && !isInCold) {
            hungerBar.BarValue -= hungerDecRate * Time.deltaTime;
            thirstBar.BarValue -= thirstINDecRate * Time.deltaTime;
		}

        if (thirstBar.BarValue <= 0f || oxygenBar.BarValue <= 0f || hungerBar.BarValue <= 0f) {
            healthBar.BarValue -= healthDecRate * Time.deltaTime;
            Debug.Log("Health: " + healthBar.BarValue);
		}
    }
}
