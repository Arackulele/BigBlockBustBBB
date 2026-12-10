using System.Collections.Generic;
using UnityEngine;

public class GainScoreRareStage : Upgrade
{

    public override Rarity rarity { get => Rarity.Rare; }
    
    public override string name => "Plane Ticket";

    public override string description() =>
        "Whenever you begin a rare Stage, immediately gain 15% of the required Score.";

    public override void OnStageStarted(Stage stage)
    {
        if (stage.rarity == Rarity.Rare)
        {
            OnActivate();
            ScoreManagement.Instance.AddRawScore((int)(LevelProgression.instance.ScoreReq * 0.15f));
        }
    }
}