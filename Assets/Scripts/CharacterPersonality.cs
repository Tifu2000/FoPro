using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CharacterPersonality : MonoBehaviour
{
    public PersonaSetting _setting;
    public UnityEvent onValueChanged;

    private CharacterManager _characterManager;

    public PossibleDisorders possibleDisorders;
    public PossibleGender possibleGender;
    public PossibleVisibility possibleVisibility;
    public PossibleAge possibleAge;

    public Disorders Disorder => _setting.disorder;
    public Gender Gender => _setting.gender;
    public Age Age => _setting.age;
    public Visibility Visibility => _setting.visibility;

    private void Awake()
    {
        _characterManager = GetComponent<CharacterManager>();
    }

    private void OnValidate()
    {
        if(Application.isPlaying)
            onValueChanged.Invoke();
    }
    public void SetMentalDisorder(Disorders disorder)
    {
        _setting.disorder = disorder;
        _characterManager.SetDisorder((int)disorder-1);
        onValueChanged.Invoke();
    }

    public void SetGender(Gender gender)
    {
        _setting.gender = gender;
        _characterManager.SetGender((int)gender-1);
        onValueChanged.Invoke();
    }
    public void SetAge(Age age)
    {
        _setting.age = age;
        _characterManager.SetAge((int)age-1);
        onValueChanged.Invoke();
    }

    public void SetVisbility(Visibility visibility)
    {
        _setting.visibility = visibility;
        _characterManager.SetVisibility((int)visibility - 1);
        onValueChanged.Invoke();
    }

    public void SetMentalDisorder(int id)
    {
        SetMentalDisorder((Disorders)id);
    }

    public void SetGender(int id)
    {
        SetGender((Gender)id);
    }

    public void SetAge(int id)
    {
        SetAge((Age)id);
    }

    public void SetVisbility(int id)
    {
        SetVisbility((Visibility)id);
    }
}

[System.Serializable]
public struct PersonaSetting
{
    public Disorders disorder;
    public Gender gender;
    public Age age;
    public Visibility visibility;

    public override string ToString()
    {
        return disorder.ToString() + " " + gender.ToString() + " " + age.ToString() + " " + visibility.ToString();
    }
}

public enum Disorders
{
    None,
    Depression,
    Anxiety,
    Schizophrenia,
    Eating,
    Depression_Atypical,
    Nothing,
}

public enum Gender
{
    None,
    Male,
    Female,
}

public enum Age
{
    None,
    Age6to9,
    Age10to12,
    Age13to18,
}

public enum Visibility
{
    None,
    Visible,
    Hidden,
}


[Flags] 
public enum PossibleDisorders
{
    Depression = 1,
    Anxiety = 2,
    Schizophrenia = 4,
    Eating = 8,
    Depression_Atypical = 16,
    NoDisorder = 32,
}

[Flags]
public enum PossibleGender
{
    Male = 1,
    Female = 2,
}

[Flags]
public enum PossibleAge
{
    Age6to9 = 1,
    Age10to12 = 2,
    Age13to18 = 4,
}

[Flags]
public enum PossibleVisibility
{
    Visible = 1,
    Hidden = 2,
}