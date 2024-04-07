using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NitrogenatorInteraction : MonoBehaviour {


    public bool isPlacingObject = false;

    public void isPlacing() {
        isPlacingObject = true;
    }

    public void onPlacing() { 

        Destroy(gameObject);
    }
}
