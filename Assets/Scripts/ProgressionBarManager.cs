using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ProgressionBarManager : MonoBehaviour
{

  [SerializeField] private Slider progressionBar; 
  [SerializeField] private float maxProgress;
  [SerializeField] private TrustBarManager _trustBarManager;
 
  private float currentProgress { get => progressionBar.value;
        set {
            if (progressionBar.value == maxProgress){
                PlayerStats._currentTrust = _trustBarManager.currentTrust;
                Debug.Log("Time for Boss fight >:)");
                if (StaticVariablesBossChoice._bossChoice == true)
                {
                    //UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Boss oder wie das heißt");
                }
                else
                {
                   //UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Score Screen? oder so Ähnlich soll auch nach Bossfight kommen");
                }
            }
            else{
                progressionBar.value = value;
            } 
        }
  }
  //Subscribed to Event OnQuestionAsked if invoked should addProgress
  void Start() {

      ConversationDecider.OnQuestionAsked += addProgress;
  }


  private void Awake() => progressionBar.maxValue = maxProgress;

    public void addProgress()
    {
        currentProgress += 10f;
    }

}
	