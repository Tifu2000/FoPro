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
}
	