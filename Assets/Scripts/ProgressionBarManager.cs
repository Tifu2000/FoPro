using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ProgressionBarManager : MonoBehaviour
{

  [SerializeField] private Slider progressionBar; 
  [SerializeField] private float maxProgress;
  private TrustBarRework _trustBar;

    private void Awake() { 
        _trustBar = GetComponent<TrustBarRework>();
        progressionBar.maxValue = maxProgress;
    }

    private float currentProgress { get => progressionBar.value;
        set {
            if (progressionBar.value == maxProgress){
                triggerEnd();
            }
            else{
                progressionBar.value = value;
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
  //Subscribed to Event OnQuestionAsked if invoked should addProgress
  void Start() {

      ConversationDecider.OnQuestionAsked += addProgress;
  }

    public void addProgress()
    {
        currentProgress += 10f;
    }

}
	