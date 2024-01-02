using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class ShowPopUp : MonoBehaviour
{

    [SerializeField] private Image _smile;
    [SerializeField] private Image _sad;
    [SerializeField] private TextMeshProUGUI _richtigeFrage;

    // Start is called before the first frame update
    void Start()
    {
        _smile.enabled = false;
        _sad.enabled = false;
        _richtigeFrage.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            StartCoroutine(PopUp(_smile, 4, _richtigeFrage));
        }
        else if (Input.GetKeyDown("s"))
        {
            StartCoroutine(PopUp(_sad, 4, _richtigeFrage));
        }
    }

    IEnumerator PopUp(Image _popUp, float delay, TextMeshProUGUI _text)
    {
        _popUp.enabled = true;
        _text.enabled = true;
        _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, 1.0f);
        _text.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, 1.0f);
        yield return new WaitForSeconds(delay);
        for (float alpha = 1.0f; alpha > 0.0f; alpha -= Time.deltaTime)
        {
            _popUp.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, alpha);
            _text.color = new Color(_popUp.color.r, _popUp.color.b, _popUp.color.g, alpha);
            yield return null;
        }
    }
}
