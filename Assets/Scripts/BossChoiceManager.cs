using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossChoiceManager : MonoBehaviour
{
    //code enables access the BossChoiceManager object from any other script
    public static BossChoiceManager Instance;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
