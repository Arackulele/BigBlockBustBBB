using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinterStage : Stage
{
    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "White Winter";

    public override string description() => "-4 Turns.";

    public override double pointsmod => 0.7;

    public override Theme Theme { get => AssetLoader.Instance.WhiteStage_Theme; }


    public override void OnAdded()
    {
        LevelProgression.instance.CurrentTurn += 4;

    }
}
