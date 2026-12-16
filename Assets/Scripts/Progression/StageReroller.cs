using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StageReroller : MonoBehaviour
{
    public static StageReroller instance;

    [SerializeField] private TextMeshProUGUI rerollButtonText;

    public int RerollCount = 1;

    public int RerollRefresh = 1;

    private void Start()
    {
        instance = this;
    }

    private void OnEnable()
    {
        if (RerollCount < RerollRefresh) RerollCount = RerollRefresh;
    }
    
    public void Reroll()
    {
        if (RerollCount > 0)
        {
            GameManager.Instance.CurrentStage = LevelProgression.instance.SelectNewStage(false);
            RerollCount--;
        }
    }

    public void GoBack()
    {
        if (LevelProgression.instance.previousStage != null)
        {
            Stage previousStage = (Stage)Activator.CreateInstance(LevelProgression.instance.previousStage);
            GameManager.Instance.CurrentStage = previousStage;
            LevelProgression.instance.previousStage = null;
        }
    }

    public void FixedUpdate()
    {
        if (rerollButtonText != null)
            rerollButtonText.text = $"Reroll ({RerollCount})";
    }
        
}
