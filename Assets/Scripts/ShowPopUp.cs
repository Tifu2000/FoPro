using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class ShowPopUp : MonoBehaviour
{

    [SerializeField] private Image _smile;
    [SerializeField] private Image _sad;

    // Start is called before the first frame update
    void Start()
    {
        _smile.enabled = false;
        _sad.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            StartCoroutine(PopUp(_smile, 4));
        }
        else if (Input.GetKeyDown("s"))
        {
            StartCoroutine(PopUp(_sad, 4));
        }
    }

    IEnumerator PopUp(Image _popUp, float delay)
    {
        _popUp.enabled = true;
        _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, 1.0f);
        yield return new WaitForSeconds(delay);
        for (float alpha = 1.0f; alpha > 0.0f; alpha -= Time.deltaTime)
        {
            _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, alpha);
            yield return null;
        }
    }
}
