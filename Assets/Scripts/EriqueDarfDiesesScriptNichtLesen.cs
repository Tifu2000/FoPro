using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EriqueDarfDiesesScriptNichtLesen : MonoBehaviour
{

    //Dieses Script ist für die ganz basic version von Blinzeln und Mundbewegung zuständig
    //Erique darf es nicht lesen, weil es schlecht geschrieben ist - aber es erfüllt dfen zweck

    public LoudnessChecker m_Checker;
    public float loudnessvalue;
    public SkinnedMeshRenderer m_SkinnedMeshRenderer;
    public float scalar;
    public Transform spine;
    public float SpineRotation;
    public float extraSpineValue;
    public bool BlinkingCooldown;
    public bool shouldbeBlinking;
    public bool blinkWayUp;
    public float BlinkRandomFloat;
    public float counter;


    // Start is called before the first frame update
    void Start()
    {
        BlinkingCooldown = false;
        BlinkRandomFloat = Random.Range(1.5f, 5);
    }

    // Update is called once per frame
    void Update()
    {
      
        

        loudnessvalue = Mathf.Sqrt(m_Checker.clipLoudness * scalar);
        if (loudnessvalue > 50)
        {
            loudnessvalue = 50;
        }
        m_SkinnedMeshRenderer.SetBlendShapeWeight(15, loudnessvalue);

       

        MoveEyebrows();

        if(BlinkingCooldown == false)
        {
            StartCoroutine(BlinkTime(BlinkRandomFloat));
        }
        
        if (shouldbeBlinking == true)
        {
            if (blinkWayUp && counter <= 6)
            {
                m_SkinnedMeshRenderer.SetBlendShapeWeight(1, counter*8);
                counter++;
            }
            else if (blinkWayUp && counter > 0)
            {
                blinkWayUp = false;
            }
            else if (!blinkWayUp && counter >= 0)
            {
                m_SkinnedMeshRenderer.SetBlendShapeWeight(1, counter*8);
                counter--;
                
            }
            else if(!blinkWayUp && counter < 0)
            {
                blinkWayUp = true;
                shouldbeBlinking = false;
            }
        }

    }

    public void MoveEyebrows()
    {
        extraSpineValue = spine.localRotation.eulerAngles.x -360 + 23.5f;
        extraSpineValue = Mathf.Abs(extraSpineValue);
        SpineRotation = (extraSpineValue/ 8.5f)*100;
     
        m_SkinnedMeshRenderer.SetBlendShapeWeight(21, SpineRotation);

    }

    

    public IEnumerator BlinkTime(float seconds)
    {
        counter = 0;
        BlinkingCooldown = true;
        shouldbeBlinking = true;
        blinkWayUp = true;
        yield return new WaitForSeconds(seconds);
        BlinkingCooldown = false;
        BlinkRandomFloat = Random.Range(1.5f, 5);



    }
}
