using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneManagerIntroBoss : MonoBehaviour
{
    [SerializeField] ConversationDecider cd;
    [SerializeField] private List<GameObject> _picture = new List<GameObject>();
    [SerializeField] private GameObject _forwardButton;
    [SerializeField] private GameObject _backwardsButton;
    [SerializeField] private GameObject _bossChoiceCanvas;
    [SerializeField] private GameObject _questionCanvas;

    private int _index = 0;

    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            ScrollForward();
        }

        if (Input.GetKeyDown("x"))
        {
            ScrollBackwards();
        }
    }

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

    public void activateBossChoicePanel() {
        _questionCanvas.SetActive(false);
        _bossChoiceCanvas.SetActive(true);
    }

    public void ScrollForward()
    {
        if(_index < _picture.Count-2)
        {
            if (!_backwardsButton.activeSelf)
            {
                _backwardsButton.SetActive(true);
            }
            Debug.Log(_index);
            _picture[_index].gameObject.SetActive(false);
            _picture[_index + 1].gameObject.SetActive(false);
            _index += 2;
            _picture[_index].gameObject.SetActive(true);
            if (_index < 16) {
                _picture[_index + 1].gameObject.SetActive(true);
            }
            
        }
        if (_index == _picture.Count-1)
        {
            _forwardButton.SetActive(false);
        }

    }

    public void ScrollBackwards()
    {
        if (_index > 0)
        {
            if (!_forwardButton.activeSelf)
            {
                _forwardButton.SetActive(true);
            }
            _picture[_index].gameObject.SetActive(false);
            if(_index < 16)
            {

                _picture[_index + 1].gameObject.SetActive(false);
            }
            
            _index -= 2;
            _picture[_index].gameObject.SetActive(true);
            _picture[_index + 1].gameObject.SetActive(true);
        }
        if (_index == 0)
        {
            _backwardsButton.SetActive(false);
        }
    }

}
