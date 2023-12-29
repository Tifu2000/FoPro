using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerIntroBoss : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeToIntro()
    {
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Intro").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Intro");
        }
    }
}
