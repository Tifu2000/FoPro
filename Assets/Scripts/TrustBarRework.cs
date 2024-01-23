using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;

public class TrustBarRework : MonoBehaviour
{
    [SerializeField] private MicroBar _trustBar;
    [SerializeField] private float maxTrust, heavyThreshhold;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _lisaGameOver;
    private bool heavyUnlocked = false;
    private float _trustvalue;

    private void Start()
    {
        _trustvalue = 0;
        _trustBar.Initialize(_trustvalue);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            reduceTrust(10);
            Debug.Log("Trust has been reduced");
            Debug.Log(_currentTrust);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            addTrust(10);
            Debug.Log("Trust has been added");
            Debug.Log(_currentTrust);
        }
    }
    public float _currentTrust
    {
        get => _trustvalue;
        set
        {
            if (_trustvalue >= heavyThreshhold)
            {
                _trustvalue = Mathf.Max(heavyThreshhold, value);
                _trustBar.UpdateHealthBar(_trustvalue);
                Debug.Log("Trust kleiner als heavy");
            }
            else
            {
                _trustvalue = value;
                _trustBar.UpdateHealthBar(_trustvalue);
            }
            if (_trustvalue >= heavyThreshhold && !heavyUnlocked) { unlockHeavy(); }
            Debug.Log("Trust in heavy");
        }
    }

    /*public float currentTrust
    {
        get => _trustBar;
        set
        {
            if (_trustBar.value >= heavyThreshhold)
            {
                _trustBar.value = Mathf.Max(heavyThreshhold, value);
            }
            else
            {
                _trustBar.value = value;
            }
            if (_trustBar.value >= heavyThreshhold && !heavyUnlocked) { unlockHeavy(); }
        }
    }*/

    //private void Awake() => _trustBar.maxValue = maxTrust;

    public void addTrust(float amount)
    {
        _currentTrust += amount; 
        _trustBar.UpdateHealthBar(_currentTrust);
    }

    public void reduceTrust(float amount)
    {
        checkforGameOver(amount);
        _currentTrust -= amount;
        _trustBar.UpdateHealthBar(_currentTrust);
    }

    private void checkforGameOver(float amount)
    {
        if (((_currentTrust - amount) < 0f && !heavyUnlocked) || ((_currentTrust - amount) < heavyThreshhold && heavyUnlocked))
        {
            _trustBar.UpdateHealthBar(_currentTrust);
            triggerGameOver();
        }
    }
    private void triggerGameOver()
    {
        StartCoroutine(gameOverDialog());
    }

    private IEnumerator gameOverDialog()
    {
        yield return new WaitForSeconds(0.1f);
        _audioSource.Pause();
        _audioSource.clip = _lisaGameOver;
        _audioSource.Play();
        yield return new WaitForSecondsRealtime(6f);
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/VerlierSzene").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/VerlierSzene");
        }
    }


    private void unlockHeavy()
    {
        heavyUnlocked = true;
        Debug.Log("Unlocked Heavy Questions!");
    }

    public bool isinHeavy()
    {
        return heavyUnlocked;
    }

    /* int _startTrust;
    int _currentTrust;
    [SerializeField] private MicroBar _trustBar;
    [SerializeField] private float _maxTrust, _heavyThreshhold;

    private void Start()
    {
        _currentTrust = 0;
        _startTrust = 10; 
        _trustBar.Initialize(_maxTrust);
    }

    private void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            reduceTrust();
            Debug.Log("Trust has been reduced");
            Debug.Log(_currentTrust);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            addTrust();
            Debug.Log("Trust has been added");
            Debug.Log(_currentTrust);
        }
    }

    public void reduceTrust()
    {
        _currentTrust -= 1;
        _trustBar.UpdateHealthBar(_currentTrust);
    }

    public void addTrust()
    {
        _currentTrust += 1;
        _trustBar.UpdateHealthBar(_currentTrust);
    }*/
}
