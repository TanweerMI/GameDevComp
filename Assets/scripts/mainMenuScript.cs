using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenuScript : MonoBehaviour {

    int restartGameIndex = 1;

    public void startGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
	}
    public void restartGame() {
        SceneManager.LoadScene(restartGameIndex);
	}

    public void quitGame() {
        Debug.Log("quit");
        Application.Quit();
	}
}
