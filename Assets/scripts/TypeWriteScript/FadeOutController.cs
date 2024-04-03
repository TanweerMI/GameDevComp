using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOutController : MonoBehaviour {

    public FadeInFadeOut fade;

    // Start is called before the first frame update
    void Start() {

        fade = FindObjectOfType<FadeInFadeOut>();
        fade.fadeOutt();
    }
    

    
}
