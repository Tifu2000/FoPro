using HtmlToPdfConverter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestHandler : MonoBehaviour
{
    public CharacterPersonality personality;
    [SerializeField] FileLister fileLister;

    public static RequestHandler Instance;
    private void Awake()
    {
        Instance = this;
    }

    public void HandleRequest(string request, string context)
    {
        switch (context)
        {
            case "":
                HandleSelectorRequest(request);
                break;
            case "downloads":
                HandleFilesRequest(request);
                break;
        }
        
    }

    void HandleFilesRequest(string request)
    {
        string[] splitRequest = request.Split("=");
        if (splitRequest[0] == "delete")
        {
            fileLister.DeleteFile(splitRequest[1]);
        }
    }

    void HandleSelectorRequest(string request)
    {
        request = request.ToLower();
        string[] splitRequest = request.Split("=");

        switch (splitRequest[0])
        {
            case "disorder":
                switch (splitRequest[1])
                {
                    case "depression":
                        personality.SetMentalDisorder(Disorders.Depression);
                        break;
                    case "nothing":
                        personality.SetMentalDisorder(Disorders.Nothing);
                        break;
                    case "anxiety":
                        personality.SetMentalDisorder(Disorders.Anxiety);
                        break;
                    case "schizophrenia":
                        personality.SetMentalDisorder(Disorders.Schizophrenia);
                        break;
                    case "eating":
                        personality.SetMentalDisorder(Disorders.Eating);
                        break;
                    case "depression_atypical":
                        personality.SetMentalDisorder(Disorders.Depression_Atypical);
                        break;
                }
                break;
            case "gender":
                switch (splitRequest[1])
                {
                    case "male":
                        personality.SetGender(Gender.Male);
                        break;
                    case "female":
                        personality.SetGender(Gender.Female);
                        break;
                }
                break;
            case "age":
                switch (splitRequest[1])
                {
                    case "6to9":
                        personality.SetAge(Age.Age6to9);
                        break;
                    case "10to12":
                        personality.SetAge(Age.Age10to12);
                        break;
                    case "13to18":
                        personality.SetAge(Age.Age13to18);
                        break;
                }
                break;
            case "difficulty":
                switch (splitRequest[1])
                {
                    case "easy":
                        personality.SetVisbility(Visibility.Visible);
                        break;
                    case "hard":
                        personality.SetVisbility(Visibility.Hidden);
                        break;
                }
                break;
        }
    }

    public WebButtonState GetBoolValue(AllSettings key)
    {
        switch (key)
        {
            case AllSettings.Disorder_Depression:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.Depression)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Depression) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Disorder_Anxiety:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.Anxiety)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Anxiety) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Disorder_Schizophrenia:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.Schizophrenia)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Schizophrenia) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Disorder_Eating:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.Eating)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Eating) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Disorder_Depression_Atypical:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.Depression_Atypical)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Depression_Atypical) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Disorder_Nothing:
                if (!personality.possibleDisorders.HasFlag(PossibleDisorders.NoDisorder)) return WebButtonState.Disabled;
                if (personality.Disorder == Disorders.Nothing) return WebButtonState.Selected;
                return WebButtonState.Idle;

            case AllSettings.Gender_Male:
                if (!personality.possibleGender.HasFlag(PossibleGender.Male)) return WebButtonState.Disabled;
                if (personality.Gender == Gender.Male) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Gender_Female:
                if (!personality.possibleGender.HasFlag(PossibleGender.Female)) return WebButtonState.Disabled;
                if (personality.Gender == Gender.Female) return WebButtonState.Selected;
                return WebButtonState.Idle;

            case AllSettings.Age_6to9:
                if (!personality.possibleAge.HasFlag(PossibleAge.Age6to9)) return WebButtonState.Disabled;
                if (personality.Age == Age.Age6to9) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Age_10to12:
                if (!personality.possibleAge.HasFlag(PossibleAge.Age10to12)) return WebButtonState.Disabled;
                if (personality.Age == Age.Age10to12) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Age_13to18:
                if (!personality.possibleAge.HasFlag(PossibleAge.Age13to18)) return WebButtonState.Disabled;
                if (personality.Age == Age.Age13to18) return WebButtonState.Selected;
                return WebButtonState.Idle;

            case AllSettings.Difficulty_Easy:
                if (!personality.possibleVisibility.HasFlag(PossibleVisibility.Visible)) return WebButtonState.Disabled;
                if (personality.Visibility == Visibility.Visible) return WebButtonState.Selected;
                return WebButtonState.Idle;
            case AllSettings.Difficulty_Hard:
                if (!personality.possibleVisibility.HasFlag(PossibleVisibility.Hidden)) return WebButtonState.Disabled;
                if (personality.Visibility == Visibility.Hidden) return WebButtonState.Selected;
                return WebButtonState.Idle;
        }
        return WebButtonState.Disabled;
    }

    public string GetLocalForCurrentSettingState(SettingType type)
    {
        switch (type)
        {
            case SettingType.Disorder:
                return "Disorder" + personality.Disorder.ToString();
        }
        return "";
    }
}

public enum WebButtonState
{
    Selected,
    Idle,
    Disabled,
}

public enum SettingType
{
    Disorder,
    Gender,
    Age,
    Difficulty,
}

public enum AllSettings
{
    Disorder_Depression,
    Disorder_Anxiety,
    Disorder_Schizophrenia,
    Disorder_Eating,
    Disorder_Depression_Atypical,
    Disorder_Nothing,
    Gender_Male,
    Gender_Female,
    Age_6to9,
    Age_10to12,
    Age_13to18,
    Difficulty_Hard,
    Difficulty_Easy,
}
