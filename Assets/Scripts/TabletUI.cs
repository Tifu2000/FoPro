using Meta.WitAi.Json;
using Meta.WitAi;
using Oculus.Interaction;
using TMPro;
using UnityEngine;
using Oculus.Voice;
using UnityEngine.UI;
using UnityEngine.Events;

public class TabletUI : MonoBehaviour
{
    public static TabletUI Singleton;

    [Header("Refferences")]
    [SerializeField] private AppVoiceExperience _voiceDetection;
    [SerializeField] private InteractableUnityEventWrapper _pushToTalkButton;
    [SerializeField] private InteractableUnityEventWrapper _tipButton;

    [Header("Refferences")]
    [SerializeField] private bool _autoListen = false;

    private EnhancedButtonVisualPro _pttbVisuals;

    [Header("Tip Refferences")]
    [SerializeField] private TextMeshProUGUI _tipText;
    [SerializeField] private Image _tipImage;

    private UnityEvent _onTipButtonPressed = new UnityEvent();
    public UnityEvent OnTipButtonPressed => _onTipButtonPressed;

    private void Awake()
    {
        Singleton = this;
        _voiceDetection.VoiceEvents.OnResponse.AddListener(OnWitResponse);
        _voiceDetection.VoiceEvents.OnError.AddListener(OnWitError);
        _pttbVisuals = _pushToTalkButton.GetComponent<EnhancedButtonVisualPro>();
        _pushToTalkButton.WhenSelect.AddListener(OnPushToTalkPressed);

        _tipButton.WhenSelect.AddListener(delegate { _onTipButtonPressed.Invoke(); });

        _pttbVisuals.SetState("Normal");
    }

    public void OnPushToTalkPressed()
    {
        _voiceDetection.Activate();
        HideTip();
        _pttbVisuals.SetState("Recording");
    }

    public void OnWitResponse(WitResponseNode Node)
    {
        _pttbVisuals.SetState("Locked");
    }

    public void OnWitError(string error, string message)
    {
        _pttbVisuals.SetState("Normal");
        Debug.LogError($"Wit Error: {error} - {message}");

        if(_autoListen)
            OnPushToTalkPressed();
    }

    public void OnAvatarStoppedTalking()
    {
        _pttbVisuals.SetState("Normal");

        if (_autoListen)
            OnPushToTalkPressed();
    }

    public void ShowTip(Sprite sprite)
    {
        _tipImage.sprite = sprite;
        _tipImage.enabled = sprite != null;
    }

    public void ShowTip(string text)
    {
        _tipText.text = text;
    }

    public void HideTip()
    {
        _tipImage.sprite = null;
        _tipText.text = "";
    }
}