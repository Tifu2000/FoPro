using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebScript : MonoBehaviour
{
    [SerializeField] string script;

    public string Render()
    {
        return "<script>" + script + "</script>";
    }
}
