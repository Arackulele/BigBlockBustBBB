using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DarkStage : Stage
{
    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Pitch Black";

    public override string description() => "Get a Turn when reaching a 5x Combo.";

    public override double pointsmod => 1.3;

    public override Theme Theme { get => AssetLoader.Instance.DarkStage_Theme; }
    
    public override int ComboGainMultiplier()
    {
        if (ScoreManagement.Instance.Combo == 4)
        {
            LevelProgression.instance.CurrentTurn--;
        }
        return 0;
    }
    
}
