using Oculus.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class SettingsUI : MonoBehaviour
{
    [Header("Refferences")]
    [SerializeField] private TextMeshProUGUI _ipAdressText;

    [Header("Hide All")]
    [SerializeField] private GameObject _charaterTraitsHolder;
    [SerializeField] private PokeUIVisual _hideAllButton;

    [Header("Selection Groups")]
    [SerializeField] SelectionGroup[] _selectionGroups;

    private UnityHTTPServer _webServer;

    private void Start()
    {
        _webServer = UnityHTTPServer.Instance;
        _ipAdressText.text = _webServer.GetHttpUrl();

        for (int i = 0; i < _selectionGroups.Length; i++)
        {
            _selectionGroups[i].Init();
        }

        //SetCharacterTraitsVissible(true);
    }

    public void RestartWebServer()
    {
        _webServer.StopServer();
        _webServer.StartServer();
        _ipAdressText.text = _webServer.GetHttpUrl();
    }

    public void ToggleCharaterTraitsVissible()
    {
        SetCharacterTraitsVissible(!_charaterTraitsHolder.activeSelf);
    }

    public void SetCategoryVisible(string name, bool visible)
    {
        SelectionGroup group = GetSelectionGroupByName(name);
        if (group != null)
            group.SetShowButtons(visible);
    }

    public void SetCharacterTraitsVissible(bool vissible)
    {
        _charaterTraitsHolder.SetActive(vissible);
        _hideAllButton.SetActive(vissible);

        for (int i = 0; i < _selectionGroups.Length; i++)
        {
            _selectionGroups[i].SetRandom(true);
        }
    }

    public void DisableAll()
    {
        for (int i = 0; i < _selectionGroups.Length; i++)
        {
            _selectionGroups[i].SelectIndex(-1, false);
        }
    }

    public SelectionGroup GetSelectionGroupByName(string name)
    { 
        for (int i = 0; i < _selectionGroups.Length; i++)
        {
            if (_selectionGroups[i].Name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                return _selectionGroups[i];
        }

        return null;
    }

    [System.Serializable]
    public class SelectionGroup
    {
        [SerializeField] private string name;
        [SerializeField] private InteractableUnityEventWrapper[] _buttons;
        [SerializeField] private InteractableUnityEventWrapper _randomButton;
        private UnityEvent<int> OnChanged = new UnityEvent<int>();
        private bool _hidden;
        private int _selected = -1;

        public string Name => name;

        public void Init()
        {
            for (int i = 0; i < _buttons.Length; i++)
            {
                int tmp = i;
                _buttons[i].WhenSelect.AddListener(delegate { SelectIndex(tmp); });
            }
            _randomButton.WhenSelect.AddListener(RandomPressed);
            _selected = -1;
        }

        public void AddOnChangedListener(UnityAction<int> action)
        {
            OnChanged.AddListener(action);
        }

        public void SetRandom(bool random)
        {
            SetShowButtons(!random);
            SelectRandom();
        }

        public void SetShowButtons(bool show)
        {
            _hidden = !show;
            _randomButton.GetComponent<EnhancedButtonVisualPro>().SetState(show ? "Random" : "Normal");

            for (int i = 0; i < _buttons.Length; i++)
                _buttons[i].GetComponent<EnhancedButtonVisualPro>().SetState(show ? "Random" : "Normal");
        }

        public void RandomPressed()
        {
            SetRandom(!_hidden);
        }

        public void SetAvalible(int avalibleBitmap)
        {
            if (_hidden) return;

            for (int i = 0; i < _buttons.Length; i++)
            {
                if((avalibleBitmap & (1 << i)) == 0)
                    _buttons[i].GetComponent<EnhancedButtonVisualPro>().SetState("Unavailable");
                else
                    _buttons[i].GetComponent<EnhancedButtonVisualPro>().SetState(_selected==i?1:0);
            }
        }

        public void SelectIndex(int id, bool notify=true)
        {
            if (_hidden) return;

            if (_selected != -1)
                _buttons[_selected].GetComponent<EnhancedButtonVisualPro>().SetState(0);

            _selected = id;

            if(_selected != -1)
                _buttons[_selected].GetComponent<EnhancedButtonVisualPro>().SetState(1);

            if(id != -1 && notify)
                OnChanged.Invoke(id);
        }

        public void SelectRandom()
        {
            SelectIndex(Random.Range(0, _buttons.Length));
        }
    }
}
