using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebElement : MonoBehaviour, IWebElement
{
    [SerializeField] string HTML;

    public string Render()
    {
        return HTML;
    }
}
