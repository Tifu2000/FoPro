using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    [Header("Refferences")]
    [SerializeField] private SettingsUI _settingsUI;
    private CharacterPersonality _personality;

    [Header("Settings")]
    [SerializeField] string _jsonFolderPath = "DEVIA/Personas";

    [Header("Changing")]
    [SerializeField] private Dictionary<PersonaSetting, Persona> _allPersonas = new Dictionary<PersonaSetting, Persona>();
    [SerializeField] private Dictionary<PersonaSetting, Persona> _filteredPersonas = new Dictionary<PersonaSetting, Persona>();

    public Persona[] SelectedPersonas => _filteredPersonas.Values.ToArray();

    /// <summary>
    /// Gets a random persona if multiple selections are valid
    /// </summary>
    public Persona SelectedPersona => _filteredPersonas.ElementAt(UnityEngine.Random.Range(0, _filteredPersonas.Count)).Value;

    private void Awake()
    {
        _personality = GetComponent<CharacterPersonality>();
        Instance = this;
    }

    private void Start()
    {
        LoadAllPersonas();
        _settingsUI.GetSelectionGroupByName("Disorder").AddOnChangedListener(SetDisorder);
        _settingsUI.GetSelectionGroupByName("Age").AddOnChangedListener(SetAge);
        _settingsUI.GetSelectionGroupByName("Gender").AddOnChangedListener(SetGender);
        _settingsUI.GetSelectionGroupByName("Visibility").AddOnChangedListener(SetVisibility);
        
        _filteredPersonas = new Dictionary<PersonaSetting, Persona>(_allPersonas);
        UpdateAvalibility();
    }

    public void SetDisorder(int id)
    {
        UpdateFilter(id, ParseDisorder);
        _settingsUI.GetSelectionGroupByName("Disorder").SelectIndex(id, false);
        _personality._setting.disorder = (Disorders)(id+1);
    }

    public void SetAge(int id)
    {
        UpdateFilter(id, ParseAge);
        _settingsUI.GetSelectionGroupByName("Age").SelectIndex(id, false);
        _personality._setting.age = (Age)(id+1);
    }

    public void SetGender(int id)
    {
        UpdateFilter(id, ParseGender);
        _settingsUI.GetSelectionGroupByName("Gender").SelectIndex(id, false);
        _personality._setting.gender = (Gender)(id+1);
    }

    public void SetVisibility(int id)
    {
        UpdateFilter(id, ParseVisibility);
        _settingsUI.GetSelectionGroupByName("Visibility").SelectIndex(id, false);
        _personality._setting.visibility = (Visibility)(id+1);
    }

    private void UpdateAvalibility()
    {
        _personality.possibleDisorders = 0;
        _personality.possibleGender = 0;
        _personality.possibleAge = 0;
        _personality.possibleVisibility = 0;

        for (int i = 0; i < _filteredPersonas.Count; i++)
        {
            PersonaSetting setting = _filteredPersonas.ElementAt(i).Key;
            _personality.possibleDisorders |= (PossibleDisorders)(1 << ((int)setting.disorder) - 1);
            _personality.possibleGender |= (PossibleGender)((int)setting.gender);
            _personality.possibleAge |= (PossibleAge)(1 << ((int)setting.age) - 1);
            _personality.possibleVisibility |= (PossibleVisibility)(1 << ((int)setting.visibility) - 1);
        }

        _settingsUI.GetSelectionGroupByName("Disorder").SetAvalible((int)_personality.possibleDisorders);
        _settingsUI.GetSelectionGroupByName("Gender").SetAvalible((int)_personality.possibleGender);
        _settingsUI.GetSelectionGroupByName("Age").SetAvalible((int)_personality.possibleAge);
        _settingsUI.GetSelectionGroupByName("Visibility").SetAvalible((int)_personality.possibleVisibility);

        _personality.onValueChanged.Invoke();
    }

    private Disorders ParseDisorder(KeyValuePair<PersonaSetting, Persona> keyValuePair) => keyValuePair.Key.disorder;
    private Age ParseAge(KeyValuePair<PersonaSetting, Persona> keyValuePair) => keyValuePair.Key.age;
    private Gender ParseGender(KeyValuePair<PersonaSetting, Persona> keyValuePair) => keyValuePair.Key.gender;
    private Visibility ParseVisibility(KeyValuePair<PersonaSetting, Persona> keyValuePair) => keyValuePair.Key.visibility;

    public void UpdateFilter<T>(int id, Func<KeyValuePair<PersonaSetting, Persona>, T> keyValuePairToSetting)
    {
        for (int i = 0; i < _filteredPersonas.Count; i++)
        {
            KeyValuePair<PersonaSetting, Persona> keyValuePair = _filteredPersonas.ElementAt(i);
            T a = keyValuePairToSetting(keyValuePair);
            T b = (T)(object)(id+1);
            print("Checking:"+a.ToString()+ " to:"+b.ToString()+ " type:"+typeof(T));
            if (!a.Equals(b))
            {
                _filteredPersonas.Remove(keyValuePair.Key);
                i--;
            }
        }

        if (_filteredPersonas.Count == 0)
        {
            print("cant find:" + id + " for type:" + typeof(T));
            _settingsUI.DisableAll();

            _personality._setting.disorder = Disorders.None;
            _personality._setting.age = Age.None;
            _personality._setting.gender = Gender.None;
            _personality._setting.visibility = Visibility.None;

            _filteredPersonas.Clear();

            foreach (KeyValuePair<PersonaSetting, Persona> keyValuePair in _allPersonas)
            {
                T setting = (T)(object)(id + 1);
                if (keyValuePairToSetting(keyValuePair).Equals(setting))
                    _filteredPersonas.Add(keyValuePair.Key, keyValuePair.Value);
            }
        }

        UpdateAvalibility();
    }

    private void LoadAllPersonas()
    {
        TextAsset[] files = Resources.LoadAll<TextAsset>(_jsonFolderPath);
        
        foreach (TextAsset file in files)
        {
            try
            {
                PersonaSetting? settings = GetFromFileName(file.name);
                if(settings != null)
                    _allPersonas.Add(settings.Value, JObject.Parse(file.text).ToObject<Persona>());
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error while loading persona: " + file.name + "\n" + e.Message+ "\nStackTrace:\n"+e.StackTrace+"\n\n");
            }
        }

        //print("Loaded:"+ _allPersonas.Count + " personas");
    }

    private PersonaSetting? GetFromFileName(string filename)
    {
        PersonaSetting setting = new PersonaSetting();

        string[] split = filename.Split('_');
        if (split[0] != "Pers") return null;

        setting.disorder = (Disorders)System.Enum.Parse(typeof(Disorders), split[1]);
        setting.age = (Age)int.Parse(split[2]);
        setting.gender = split[3] == "W" ? Gender.Female : Gender.Male;
        setting.visibility = split[4] == "L" ? Visibility.Visible : Visibility.Hidden;

        return setting;
    }

    private void CreateDemoFile()
    {
        Persona demo = new Persona();
        demo.name = "Lisa";
        demo.categories = new Persona.Category[] { new Persona.Category() {name="Anfang", questions = new Persona.Question[] { new Persona.Question() { intention="SayingHello", soundName="Hallo.mp3"} } } };

        string json = JsonConvert.SerializeObject(demo);
        System.IO.File.WriteAllText("Assets/Resources/DEVIA/Personas/Lisa.json", json);
    }

}
