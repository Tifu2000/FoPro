using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ProgressionBarManager : MonoBehaviour
{

  [SerializeField] private float maxProgress;
  [SerializeField] private TextMeshProUGUI progressCount;
  private TrustBarRework _trustBar;
   private float _currentProgressInt;

    private void Awake() { 
        _trustBar = GetComponent<TrustBarRework>();
        _currentProgressInt = 0;
    }

    private float currentProgress { get => _currentProgressInt;
        set {
            if (_currentProgressInt == maxProgress){
                triggerEnd();
            }
            else{
                _currentProgressInt += value;
                progressCount.text = currentProgress.ToString() + " / 59 Fragen gestellt";
            } 
        }
  }

    public void triggerearlyEnd() {
        PlayerStats._currentTrust = 500f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/PreFightScene");
    }

    public void triggerEnd() {
        PlayerStats._currentTrust = _trustBar._currentTrust;
        Debug.Log("Time for Boss fight >:)");
        if (PlayerStats._bossChoice == true)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/PreFightScene");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/GewinnSzeneNoBoss");
        }
    }

    public void addProgress()
    {
        currentProgress = currentProgress + 1;
    }

}
	