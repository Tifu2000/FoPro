using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static System.TimeZoneInfo;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class StartGame : MonoBehaviour
{
    public void onButtonpress() {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Intro");
        StartCoroutine(LoadAsyncOperation());

    }

    IEnumerator LoadAsyncOperation()
    {
        AsyncOperation gameLevel = SceneManager.LoadSceneAsync("Scenes/Intro");
        gameLevel.allowSceneActivation = false; // stop the level from activating

        yield return new WaitForSeconds(1);

        gameLevel.allowSceneActivation = true; // this will enter the level now
    }
}
