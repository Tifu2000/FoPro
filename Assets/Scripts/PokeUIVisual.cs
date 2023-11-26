using Oculus.Interaction;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PokeUIVisual : MonoBehaviour
{
    private float _startPosZ;

    [Header("Refferences")]
    public Image _image;
    public Image _Sprite;
    public TMPro.TextMeshProUGUI _text;

    [Header("Sprite Settings")]
    [SerializeField] private bool _changeSprite;
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Sprite _activeSprite;
    [SerializeField] private Sprite _lockedSprite;

    [Header("Color Settings")]
    [SerializeField] private bool _changeColor;
    [SerializeField] private Color _normalColor = new Color(0.5F, 0.5F, 0.5F, 0.36F);
    [SerializeField] private Color _lockedColor = new Color(0.3F, 0.3F, 0.3F, 0.21F);
    [SerializeField] private Color _pressedColor = new Color(0.7F, 0.7F, 0.7F, 0.7F);
    [SerializeField] private Color _activeColor = new Color(0.5F, 0.57F, 0.37F, 1);

    [Header("Changing")]
    [SerializeField] private ButtonStatus _status = ButtonStatus.inactive;

    public void SetActive(bool active)
    {
        if(_status != ButtonStatus.locked)
            _status = active ? ButtonStatus.active : ButtonStatus.inactive;
    }

    public void SetLocked(bool locked)
    { 
        GetComponent<PokeInteractableVisual>().enabled = !locked;
        _status = locked?ButtonStatus.locked : ButtonStatus.inactive;
        _text.enabled = !locked;
       
        if(_changeSprite)
            _Sprite.sprite = locked ? _lockedSprite : _normalSprite;

        if(_changeColor)
            _image.color = locked ? _lockedColor : _normalColor;
    }

    private void Awake()
    {
        _startPosZ = transform.localPosition.z;
    }

    private void Update()
    {
        if (_status == ButtonStatus.locked)
            return;

        float pos = Mathf.InverseLerp(_startPosZ, 0, transform.localPosition.z);
        if (_changeColor)
        {
            if (_status == ButtonStatus.active)
            {
                _image.color = Color.Lerp(_activeColor, _pressedColor, pos);
            }
            else
            {
                _image.color = Color.Lerp(_normalColor, _pressedColor, pos);
            }
        }
        if (_changeSprite)
        {
            if (_status == ButtonStatus.active)
            {
                _Sprite.sprite = _activeSprite;
            }
            else
            {
                _Sprite.sprite = _normalSprite;
            }
        }
    }

    public enum ButtonStatus
    { 
        locked,
        inactive,
        active
    }
}
