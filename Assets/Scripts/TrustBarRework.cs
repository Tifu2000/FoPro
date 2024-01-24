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
        _trustBar.Initialize(maxTrust);
        _trustBar.UpdateHealthBar(0);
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
                Debug.Log("Trust größer als heavy");
            }
            else
            {
                _trustvalue = value;
                _trustBar.UpdateHealthBar(_trustvalue);
            }
            if (_trustvalue >= heavyThreshhold && !heavyUnlocked) { 
                unlockHeavy(); 
                _trustBar.GetComponent<>
                Debug.Log("Trust in heavy"); 
            }
        }
    }

    public void addTrust(float amount)
    {
        _currentTrust += amount; 
    }

    public void reduceTrust(float amount)
    {
        checkforGameOver(amount);
        _currentTrust -= amount;
    }

    private void checkforGameOver(float amount)
    {
        if (((_currentTrust - amount) < 0f && !heavyUnlocked) || ((_currentTrust - amount) < heavyThreshhold && heavyUnlocked))
        {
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
}
