using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WebFile
{
    public string name;
    public string extension;
    [Multiline]
    public string content;
}
