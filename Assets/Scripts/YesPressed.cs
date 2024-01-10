using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
 
  public void YesIsPressed()
    {
        StaticVariablesBossChoice._bossChoice = true;
    }

  public void NoIsPressed()
    {
        StaticVariablesBossChoice._bossChoice = false;
    }
}

