using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
 
  public void YesIsPressed()
    {
        PlayerStats._bossChoice = true;
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Main").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scenes/Main");

        }
    }

  public void NoIsPressed()
    {
        PlayerStats._bossChoice = false;
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Main").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scenes/Main");

        }
    }
  public void NeustartIsPressed()
    {
        PlayerStats._bossChoice = false;
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Intro").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scenes/Intro");

        }
    }
}

