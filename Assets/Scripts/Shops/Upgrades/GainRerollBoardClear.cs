using System.Collections.Generic;
using UnityEngine;

public class GainRerollBoardClear : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Drivers License";

    public override string description() => "Whenever you clear a full board, gain a reroll.";
    
    public override void AfterBlocksPlaced()
    {
        foreach (var b in GameBoard.instance.GridMap)
        {
            if (b) return;
        }

        StageReroller.instance.RerollCount++;
        OnActivate();
    }
}
