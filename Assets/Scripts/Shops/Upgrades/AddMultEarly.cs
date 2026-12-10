using System.Collections.Generic;
using UnityEngine;

public class AddMultEarly : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Ceramic Mug";

    public override string description() => "On the first turn of a stage, gain 6 mult.";

    public override float GlobalPointsMultiplier()
    {
        if (LevelProgression.instance.CurrentTurn < 2) return 6;
        return 0;
    }
}
