using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CategoryUIPrefab : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private Transform _barHolder;
    [SerializeField] private Image _iconImage;
    private int _questionCount;
    private float _targetFill;
    //bools für Taliyahs Animation:
    //public bool shouldGetBig = false;
    //public bool isBig = false;
    public int positionNumber;
    public Transform[] _TargetPositions;
    
    public bool isOnTheirWayToPos0;
    


    void Update()
    {
        _fillImage.fillAmount = Mathf.Lerp(_fillImage.fillAmount, _targetFill, Time.deltaTime * 3);
        if(isOnTheirWayToPos0)
        {
            if(transform == _TargetPositions[0])
            {
                gameObject.SetActive(false);
            }
        }

    }

    //CategoryNumber ist von Taliyah, damit ich weiß, die wievielte Kategorie das ist
    public void Init(Sprite icon, int questionCount, int CategoryNumber, Transform[] Positions)
    {
        _fillImage.fillAmount = 0;
        _iconImage.sprite = icon;
        _questionCount = questionCount;

        for (int i = 0; i < questionCount; i++)
        {
            float angle = (360 / questionCount * i) + 180;
            AddBar(angle);
        }

        _TargetPositions = Positions;
        positionNumber = CategoryNumber + 3;//+3 weil die erste kategorie in der Mitte, also auf Position 3, anfängt
        SetPositionNumber(0);
    }

    private void AddBar(float angle)
    {
        GameObject bar = new GameObject("Bar", typeof(Image));
        bar.transform.SetParent(_barHolder.transform, false);
        bar.GetComponent<RectTransform>().sizeDelta = new Vector2(4.5f, 0);
        bar.GetComponent<RectTransform>().anchorMin = new Vector2(0.5F, 0.5F);
        bar.GetComponent<RectTransform>().anchorMax = new Vector2(0.5F, 1);
        bar.GetComponent<RectTransform>().pivot = new Vector2(0.5F, 0);
        bar.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0, 0, angle);
        //setze die Farbe auf #0E466A
        bar.GetComponent<Image>().color = new Color(0.05F, 0.27F, 0.42F);


        _fillImage.fillAmount = 0;
    }

    public void SetSize(Vector2 vector2)
    {
        GetComponent<RectTransform>().sizeDelta = vector2;
    }

    public void SetFill(int fill)
    {
        _targetFill = (float)fill / _questionCount;
    }

    public void AddQuestionComplete()
    {
        _targetFill += 1f / _questionCount;
    }

    public void SetPositionNumber(int Steps)
    {
        positionNumber -= Steps;
        if (positionNumber >= 0 && positionNumber <= 6)
        {
            transform.DOMove(_TargetPositions[positionNumber].position, 1);
            transform.DOScale(_TargetPositions[positionNumber].localScale, 1);
            _iconImage.enabled = true;
            _fillImage.enabled = true;

        }
        else if (positionNumber > 6)
        {
            transform.position = _TargetPositions[6].position;
        }

        if(positionNumber == 0)
        {
            isOnTheirWayToPos0 = true;
        }
        /*
        if(positionNumber == 0)
        {
            transform.DOMove(_TargetPos0, 1);
            isOnTheirWayToPos0 = true;
        }
        else if(positionNumber == 1)
        {
            transform.DOMove(_TargetPos0, 1);
        }
        else if(positionNumber == 2)
        {
            //isBig = false;
        }
        else if(positionNumber == 3)
        {
            //isBig = true;
            //shouldGetBig = false;
        }
        else if(positionNumber == 4)
        {
            //shouldGetBig = true;
        }
        else if(positionNumber == 5)
        {

        }
        else(positionNumber == 6)
        {

        }
        */
        
    }

}
