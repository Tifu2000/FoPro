using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ProgressCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TrustBarRework _trustBarManager;

    int _questionCount = 0;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            addProgress();
            Debug.Log("Progress has been added");
            Debug.Log(_questionCount);
        }

    }
    public int Count
    {
        get
        {
            return _questionCount;
        }

        set
        {
            _questionCount = value;
            UpdateHUD();
        }

    }

    private void UpdateHUD()
    {
        _progressText.text = _questionCount.ToString() + "von 59";
    }
    /* private float currentProgress
    {
        get => progressionBar.value;
        set
        {
            if (progressionBar.value == maxProgress)
            {
                triggerEnd();
            }
            else
            {
                progressionBar.value = value;
            }
        }
    }*/

    public void triggerearlyEnd()
    {
        PlayerStats._currentTrust = 500f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/PreFightScene");
    }

    public void triggerEnd()
    {
        PlayerStats._currentTrust = _trustBarManager._currentTrust;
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
    void Start()
    {
        ConversationDecider.OnQuestionAsked += addProgress;
    }


    private void Awake()
    {
        UpdateHUD();
        //ProgressCounter.maxValue = maxProgress;
    }

    public void addProgress()
    {
        Count += 1;
        //currentProgress += 10f;
    }
}
