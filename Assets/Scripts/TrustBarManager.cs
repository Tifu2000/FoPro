using UnityEngine;
using UnityEngine.UI;

public class TrustBarManager : MonoBehaviour
{
    [SerializeField] private Slider trustBar;
    [SerializeField] private float maxTrust, heavyThreshhold;
    private bool heavyUnlocked = false;

    private float currentTrust { get => trustBar.value;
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

    public void Update()
    {
        //To Test from Home

        if (Input.GetKeyDown(KeyCode.A)) {
            addTrust(10f);
            Debug.Log("Current Trust: " + currentTrust);
        }
        if (Input.GetKeyDown(KeyCode.S)) {
            reduceTrust(10f);
            Debug.Log("Current Trust: " + currentTrust);
        }
    }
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
        Debug.Log("Game Over!");
    }

    private void unlockHeavy() {
        heavyUnlocked = true;
        Debug.Log("Unlocked Heavy Questions!");
    }

    public bool isinHeavy() {
        return heavyUnlocked;
    }
 
}
