using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TrustBarManager : MonoBehaviour
{
    [SerializeField] private Slider trustBar;
    [SerializeField] private float maxTrust, heavyThreshhold;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _lisaGameOver;
    private bool heavyUnlocked = false;

    public float currentTrust { get => trustBar.value;
        set {
            if (trustBar.value >= heavyThreshhold)
            {
                trustBar.value = Mathf.Max(heavyThreshhold, value);
            }
            else {
                trustBar.value = value;
            }
            if (trustBar.value >= heavyThreshhold && !heavyUnlocked) { unlockHeavy();}
        }
    }

    private void Awake() => trustBar.maxValue = maxTrust;

    public void addTrust(float amount) => currentTrust += amount;

    public void reduceTrust(float amount) {
        checkforGameOver(amount);
        currentTrust -= amount;
    }

    private void checkforGameOver(float amount) {
        if (((currentTrust - amount) < 0f && !heavyUnlocked) || ((currentTrust - amount) < heavyThreshhold && heavyUnlocked)) {
            triggerGameOver();
        }
    }
    private void triggerGameOver() {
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


    private void unlockHeavy() {
        heavyUnlocked = true;
        Debug.Log("Unlocked Heavy Questions!");
    }

    public bool isinHeavy() {
        return heavyUnlocked;
    }
 
}
