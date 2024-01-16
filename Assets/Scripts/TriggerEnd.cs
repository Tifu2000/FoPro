using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerEnd : MonoBehaviour
{
    [SerializeField] private GameObject _canvas;
    [SerializeField] private GameObject _professor;

    public void triggerEnd() {
        StartCoroutine(startEndTimer());
    }

    private IEnumerator startEndTimer()
    {
        _professor.SetActive(false);
        _canvas.SetActive(true);
        yield return new WaitForSeconds(9);
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/BossStage").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/BossStage");
        }
    }
}
