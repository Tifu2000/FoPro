using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnhancedButtonVisualPro : MonoBehaviour
{
    private float _startPosZ;

    [Header("Refferences")]
    [SerializeField] private Image _backgroundImage;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMPro.TextMeshProUGUI _text;
    [SerializeField] private Transform _visualMovingObject;

    [Header("Colors")]
    [SerializeField] private Color _pressedColor = new Color(0.7F, 0.7F, 0.7F, 0.7F);

    [Header("Button States")]
    [SerializeField] private ButtonState[] _states;

    [Header("Changing")]
    [SerializeField] private int _state = 0;
    [SerializeField] private Color _currentColor = new Color(0.5F, 0.5F, 0.5F, 0.36F);

    private ButtonState CurrentState => _states[_state];

    [ContextMenu("AssignCurrentAsFirstState")]
    private void AssignCurrentAsFirstState()
    {
        _states[0].SetSprite(_iconImage.sprite);
    }

    [ContextMenu("SetToFirstState")]
    private void SetToFirstState()
    {
        SetState(0);
    }

    private void Reset()
    {
        _states = new ButtonState[]
            {
            new ButtonState("Normal",false,null,true, new Color(0.5F, 0.5F, 0.5F, 0.36F)),
            new ButtonState("Active", false, null, true, new Color(0.5F, 0.57F, 0.37F, 1)),
            };
    }

    private void Awake()
    {
        _startPosZ = _visualMovingObject.localPosition.z;
        SetState(0);
    }

    private void Update()
    {
        float pos = Mathf.InverseLerp(_startPosZ, 0, _visualMovingObject.localPosition.z);
        _backgroundImage.color = Color.Lerp(_currentColor, _pressedColor, pos);
    }

    public void SetState(string stateName)
    {
        for (int i = 0; i < _states.Length; i++)
        {
            if (_states[i].Name.Equals(stateName, System.StringComparison.OrdinalIgnoreCase))
            {
                SetState(i);
                return;
            }
        }
        Debug.LogError("Cant find Button state with name:" + stateName);
    }

    public void SetState(int state)
    {
        _state = state;
        _backgroundImage.color = _currentColor = CurrentState.ShouldChangeColor(out Color color) ? color : _currentColor; // was ist das für eine fucking geile Zeile. Danke Copilot <3
        _iconImage.sprite = CurrentState.ShouldChangeSprite(out Sprite sprite) ? sprite : _iconImage.sprite;
        _iconImage.color = CurrentState.ShouldChangeImageColor(out Color iconColor) ? iconColor : Color.white;
        _text.gameObject.SetActive(CurrentState.ShowText);
    }

    [System.Serializable]
    public class ButtonState
    {
        [SerializeField] private string _name;
        [SerializeField] private bool _changeSprite = false;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private bool _changeColor = false;
        [SerializeField] private bool _setImageToColor = true;
        [SerializeField] private Color _color;
        [SerializeField] private bool _showText = true;

        public void SetSprite(Sprite sprite)
        {
            _sprite = sprite;
            _changeSprite = true;
        }

        public ButtonState(string name, bool changeSprite, Sprite sprite, bool changeColor, Color color)
        {
            _name = name;
            _changeSprite = changeSprite;
            _sprite = sprite;
            _changeColor = changeColor;
            _color = color;
        }

        public string Name => _name;

        public bool ShowText => _showText;

        public bool ShouldChangeSprite(out Sprite sprite)
        {
            sprite = _sprite;
            return _changeSprite;
        }

        public bool ShouldChangeImageColor(out Color color)
        {
            color = _color;
            return _setImageToColor;
        }

        public bool ShouldChangeColor(out Color color)
        {
            color = _color;
            return _changeColor;
        }
    }
}
