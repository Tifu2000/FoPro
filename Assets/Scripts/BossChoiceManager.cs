using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossChoiceManager : MonoBehaviour
{
    //code enables access the BossChoiceManager object from any other script
    public static BossChoiceManager Instance;

    public bool _bosschoice;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
