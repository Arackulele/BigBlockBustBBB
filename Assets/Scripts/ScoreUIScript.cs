using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUIScript : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI ScoreText;

    [SerializeField]
    private TextMeshProUGUI SpendingScoreText;

    [SerializeField]
    private TextMeshProUGUI CurrentMultPrefab;
    
    [SerializeField] private Scrollbar scrollbar;


    private void Update()
    {
        ColorBlock cb = scrollbar.colors;

        if (LayerProgression.Instance.GetCurrentEvent() == EventType.BossStage)
        {
            double HP = Math.Round((double)LevelProgression.instance.ScoreReq - (double)ScoreManagement.Instance.Score, 1);
            ScoreText.text = "" + HP + "/" + LevelProgression.instance.ScoreReq;
            scrollbar.size = Math.Min((float)HP / LevelProgression.instance.ScoreReq, 1f);

            cb.disabledColor = Color.darkRed;
        }
        else
        {
            ScoreText.text = "" + Math.Round((double)ScoreManagement.Instance.Score, 1) + "/" + LevelProgression.instance.ScoreReq;
            scrollbar.size = Math.Min(ScoreManagement.Instance.Score / LevelProgression.instance.ScoreReq, 1f);
            
            cb.disabledColor = Color.paleGreen;
        }
        scrollbar.colors = cb;

        
        SpendingScoreText.text = "" + Math.Round(ScoreManagement.Instance.UnspentScore, 2);
        CurrentMultPrefab.text = "" + ScoreManagement.Instance.Combo + "/" + Math.Round(ScoreManagement.Instance.GetMult(), 2);

    }


}
