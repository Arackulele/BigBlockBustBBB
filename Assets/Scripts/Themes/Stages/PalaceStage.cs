using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PalaceStage : Stage
{
    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Purple Palace";

    public override string description() => "If 4 or less blocks are on the board at the end of a turn, they will be cleared instantly.";

    public override double pointsmod => 1.2;

    public override Theme Theme { get => AssetLoader.Instance.PalaceStage_Theme; }

    public override void OnTurnPassed(int turn)
    {
        //ToDo: Mechanic
    }
}
