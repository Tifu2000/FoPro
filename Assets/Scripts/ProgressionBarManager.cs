using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ProgressionBarManager : MonoBehaviour
{

  [SerializeField] private Slider progressionBar; 
  [SerializeField] private float maxProgress;
 
  private float currentProgress { get => progressionBar.value;
        set {
            if (progressionBar.value == maxProgress){
                Debug.Log("Time for Boss fight >:)");
            }
            else{
                progressionBar.value = value;
            } 
        }
  }
  //Subscribed to Event OnQuestionAsked if invoked should addProgress
  void Start() {

      ConversationDecider.OnQuestionAsked += testFunction;
  }

 /* public void onEnable()
  {
      Actions.OnQuestionAsked += addProgress;
  }

  public void onDisable()
  {
      Actions.OnQuestionAsked -= addProgress;
  }*/

  private void Awake() => progressionBar.maxValue = maxProgress;

    public void Update()
    {
        //To Test from Home

        if (Input.GetKeyDown(KeyCode.J)) {
            addProgress(10f);
            Debug.Log("Current Progress: " + currentProgress);
        }
    }
    public void addProgress(float amount) => currentProgress += amount;
    /*public void addProgress(float amount) {
        currentProgress += amount;
        Debug.Log("Current Progress: " + currentProgress);
    }*/

    public void testFunction(){
        Debug.Log("testfunktion für event");
    }
}
	