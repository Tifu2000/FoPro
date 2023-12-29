using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerIntroBoss : MonoBehaviour
{
    [SerializeField] ConversationDecider cd;
    public void ChangeToIntro()
    {
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Intro").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Intro");
        }
    }
    public void ChangeToMain()
    {
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Main").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Scenes/Main");

        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
    }

    private void SceneLoaded(Scene scene, LoadSceneMode mode) {
        if (scene == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Main")) {
            //GameObject player = GameObject.FindGameObjectWithTag("Player");
            //player.transform.position = new Vector3(-0.202f, 0, -0.094f);
            //cd.StartSession();
        }
    }

}
