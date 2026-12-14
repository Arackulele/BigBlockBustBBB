using System.Collections.Generic;
using UnityEngine;

public abstract class MoreRareStagesConsumable : StageChangeConsumable
{
    
    public override string name => "Travel Coupon";

    public override string description() => "Rare Stages are 4% more likely to appear.";
    public override Rarity rarity => Rarity.Rare;
    
    public override void OnDrop(Vector2 pos)
    {
        LevelProgression.instance.RareChance += 4;
        UsedUp();
    }
}
