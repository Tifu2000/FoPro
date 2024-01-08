using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YesPressed : MonoBehaviour
{
    public static YesPressed Instance;
    private bool _bossChoice;
  public void YesIsPressed()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _bossChoice = true;
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
