using System.Collections.Generic;
using UnityEngine;

public class TurnSpecificMult : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Crazy Eight";

    public override string description() => "If you have 2 blocks left in hand, gain 2 mult, if you have only 1, gain 3.";

    public override float GlobalPointsMultiplier()
    {
        if (BlockPlacementArea.instance.BlocksLeft == 2) return 2;
        if (BlockPlacementArea.instance.BlocksLeft == 1) return 3;

        return 0;
    }
}
