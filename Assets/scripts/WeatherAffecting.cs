using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class WeatherAffecting : MonoBehaviour {


    public postProcessCameraController pVol;
    public float countdown;
    public int restartBuildIndexl = 3;

    [Header("RATES - OXYGEN")]
    public float coldOxyDecRate = 1f; //more fast, in cold environment
                                      //public float hotOxyDecRate = 0.5f; //less fast, in hot environment

    [Header("RATES - THIRST")]
    //public float coldThirstDecRate = 0.5f; // less fast in cold environment
    public float hotThirstDecRate = 1f; // more fast in hot environment

    [Header("NORMAL RATES VALUES")]
    public float healthDecRate = 1f; //health dec

    public float norOxyDecRate = 1.3f;
    public float norHungerDecRate = 1.3f;
    public float norThirsDecRate = 1.3f;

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

    [Header("Bools")]
    public bool isInCold;
    public bool isInHot;
    public bool inBase;

    [Header("Audio")]
    public AudioClip clip;
    public AudioSource src;
    public AudioSource astronaut;
    public AudioClip breathing;


    private void OnTriggerExit2D(Collider2D collision) {
		if (collision.tag == "Player") {

            if (pVol.isCold) {
                Debug.Log("COLD");

                isInCold = true;
                isInHot = false;
                inBase = false;


            }

            else if (pVol.isHot) {
                Debug.Log("HOT");

                isInCold = false;
                isInHot = true;
                inBase = false;

            }
            //normal weather
            else {
                isInCold = false;
                isInHot = false;
                inBase = false;
            }
            
		}
	}

	private void OnTriggerEnter2D(Collider2D collision) {
        //inside base
        if (collision.tag == "Player") {
            isInHot = false;
            isInCold = false;
            inBase = true;

        }



    }

	private void Start() {
        thirstBar.BarValue = ThirstStartVal;
        oxygenBar.BarValue = OxyStartVal;
        healthBar.BarValue = HealthStartVal;
        hungerBar.BarValue = HungerStartVal;
        src = GetComponent<AudioSource>();

	}

	// Update is called once per frame
	void Update() {
        if (pVol == null) {
            pVol = FindObjectOfType<postProcessCameraController>();
        }

        //OUTSIDE BASES
        if (inBase)
        {
            astronaut.clip = breathing;
            astronaut.Play();
        }

        //COLD WEATHER
        if (isInCold) {
            oxygenBar.BarValue -= coldOxyDecRate * Time.deltaTime; //faster 
            thirstBar.BarValue -= norThirsDecRate * Time.deltaTime; //normal
            hungerBar.BarValue -= norHungerDecRate * Time.deltaTime; //normally
            //thirstBar.BarValue -= thirstOUTDecRate * Time.deltaTime;
            //Debug.Log("Oxygen: " + oxygenBar.BarValue);
        }

        //HOT WEATHER
        else if (isInHot) {
            thirstBar.BarValue -= hotThirstDecRate * Time.deltaTime; //faster 
            oxygenBar.BarValue -= norOxyDecRate * Time.deltaTime; //normal
            hungerBar.BarValue -= norHungerDecRate * Time.deltaTime; //normally
            //Debug.Log("Thirst: " + thirstBar.BarValue);
        } 

        //NORMAL WEATHER AND PLAYER IS OUTSIDE THE BASE, IT WILL DECREASE NORMALLY
        else if (!isInHot && !isInCold && !inBase) { 
            hungerBar.BarValue -= norHungerDecRate * Time.deltaTime;
            thirstBar.BarValue -= norThirsDecRate * Time.deltaTime;
            oxygenBar.BarValue -= norOxyDecRate * Time.deltaTime;
		}

        if (inBase && (thirstBar.BarValue <= 0f || hungerBar.BarValue <= 0f)) {
            healthBar.BarValue -= healthDecRate * Time.deltaTime;
            Debug.Log("Health: " + healthBar.BarValue);
		}
        else if (!inBase && (oxygenBar.BarValue <= 0f || thirstBar.BarValue <= 0f || hungerBar.BarValue <= 0f))
        {
            healthBar.BarValue -= healthDecRate * Time.deltaTime;
            Debug.Log("Health: " + healthBar.BarValue);
        }

        if (healthBar.BarValue <= 0f) {
            SceneManager.LoadScene(restartBuildIndexl);
		}

        countdown -= Time.deltaTime;
        if (countdown <= 0 && ((oxygenBar.BarValue <= 20f && !inBase) || thirstBar.BarValue <= 20f || hungerBar.BarValue <= 20f))
        {
            src.clip = clip;
            src.Play();
            countdown = 2f;
        }
        else if(oxygenBar.BarValue >= 20f && thirstBar.BarValue >= 20f && hungerBar.BarValue >= 20f)
        {
            src.Stop();
        }
    }
}
