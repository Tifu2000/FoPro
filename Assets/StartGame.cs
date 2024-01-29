using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static System.TimeZoneInfo;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class StartGame : MonoBehaviour
{
    private bool _buttonPressed = false;
    public void onButtonpress() {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Intro");
        if (!_buttonPressed)
        {
            _buttonPressed = true;
            StartCoroutine(LoadAsyncOperation());
        }

    }

    IEnumerator LoadAsyncOperation()
    {
        AsyncOperation gameLevel = SceneManager.LoadSceneAsync("Scenes/Intro");
        gameLevel.allowSceneActivation = false; // stop the level from activating

        yield return new WaitForSeconds(2);

        gameLevel.allowSceneActivation = true; // this will enter the level now
    }
}
