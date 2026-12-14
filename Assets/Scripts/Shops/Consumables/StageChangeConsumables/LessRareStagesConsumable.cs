using System.Collections.Generic;
using UnityEngine;

public abstract class LessRareStagesConsumable : StageChangeConsumable
{
    
    public override string name => "Travel Map";

    public override string description() => "Rare Stages are 3% less likely to appear.";
    public override Rarity rarity => Rarity.Common;
    
    public override void OnDrop(Vector2 pos)
    {
        LevelProgression.instance.RareChance -= 3;
        UsedUp();
    }
}
