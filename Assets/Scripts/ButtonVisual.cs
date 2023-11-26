using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(InteractableUnityEventWrapper))]
public class ButtonVisual : MonoBehaviour
{
    [SerializeField] private ChangeType _normalChange;
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Color _normalColor;

    [SerializeField] private ChangeType _hoverChange;
    [SerializeField] private Sprite _hoverSprite;
    [SerializeField] private Color _hoverColor;

    [SerializeField] private ChangeType _pressedChange;
    [SerializeField] private Sprite _pressedSprite;
    [SerializeField] private Color _pressedColor;


    private void Awake()
    {
        InteractableUnityEventWrapper wrapper = GetComponent<InteractableUnityEventWrapper>();
        wrapper.WhenHover.AddListener(OnHover);
        wrapper.WhenUnhover.AddListener(OnUnhover);
        wrapper.WhenSelect.AddListener(OnClick);
        wrapper.WhenUnselect.AddListener(OnRelease);
    }

    private void OnHover()
    { 
        
    }

    private void OnUnhover()
    {

    }

    private void OnClick()
    { 
    
    }

    private void OnRelease()
    { 
    
    }

    [System.Flags]
    private enum ChangeType
    { 
        color = 1,
        sprite = 2
    }
}
