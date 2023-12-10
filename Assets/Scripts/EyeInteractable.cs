using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EyeInteractable : MonoBehaviour
{
    public bool IsHovered { get => IsHovered; set { Debug.Log("Looked at Lisa"); } }

}
