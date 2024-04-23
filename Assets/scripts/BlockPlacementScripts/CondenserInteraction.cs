using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CondenserInteraction : MonoBehaviour {


    public bool isPlacingObject = false;

    public void isPlacing() {
        isPlacingObject = true;
    }

    public void onPlacing() { 

        Destroy(gameObject);
        isPlacingObject = false;
    }
}
