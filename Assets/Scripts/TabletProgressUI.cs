using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;


public class TabletProgressUI : MonoBehaviour
{
    [Header("Refferences")]
    [SerializeField] private GameObject _categoryPrefab;
    [SerializeField] private Transform _categoryHolder;
    [SerializeField] private CharacterManager _cahracterManager;

    [Header("Settings")]
    [SerializeField] private int _inactiveSize = 70;
    [SerializeField] private int _activeSize = 150;

    private CategoryUIPrefab[] _categoryObjects;

    public Transform[] _targetPositions;


    //Bereitet alle Kategorien vor und stellt Icons etc ein.
    public void SetCategories(Persona persona)
    {
        _categoryObjects = new CategoryUIPrefab[persona.categories.Length];
        for (int i = 0; i < persona.categories.Length; i++)
        {
            _categoryObjects[i] = Instantiate(_categoryPrefab, _categoryHolder).GetComponent<CategoryUIPrefab>();
            Sprite sprite = Resources.Load<Sprite>("DEVIA/Emoji/" + persona.categories[i].imageName);
            _categoryObjects[i].Init(sprite, persona.categories[i].questions.Length, i, _targetPositions);


        }
        //(Taliyah:) Ich glaube das ist inzwischen nicht mehr notwendig
        //SelectCategory(0);
    }

    //Ich (Taliyah) muss noch einfügen, dass es richtig auf dem Bildschirm angezeigt, platziert und formatiert wird
    public void SelectCategory(int id)
    {
        for (int i = 0; i < _categoryObjects.Length; i++)
        {
            if ((i==id))
            {
                _categoryObjects[i].SetSize(Vector2.one * (_activeSize)); //kann ich glaub ich irrelevant machen
                
            }
            else
            {
                _categoryObjects[i].SetSize(Vector2.one * (_inactiveSize));
            }

        }
    }

    //Visuelle Componente für Progress in Kategorie wird aktualisiert
    public void SetCategoryFill(int category, int fill)
    {
        _categoryObjects[category].SetFill(fill);
    }

    public void AddQuestionComplete(int categoryID)
    {
        _categoryObjects[categoryID].AddQuestionComplete();
    }

    //Taliyahs Animationsversuch:
    //Sobald Funktion aufgerufen wird, sollen alle Kategorien nach links verschoben werden und die, die skalierung für die großen Slots soll verändert werden
    public void StartNextProgressAnimation()
    {
        //Starts the Next Animation by setting every categoryPosition one down
        for (int i = 0; i < _categoryObjects.Length; i++)
        {
            _categoryObjects[i].SetPositionNumber(1);
        }
        

    }
}
