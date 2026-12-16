using System.Collections.Generic;
using UnityEngine;

public class AddRerollBigConsumable : StageChangeConsumable
{
    
    public override string name => "Vacation request form";

    public override string description() => "Gain 4 Rerolls.";
    public override Rarity rarity => Rarity.Rare;
    
    public override void OnDrop(Vector2 pos)
    {
        StageReroller.instance.RerollCount+=4;
        UsedUp();
    }
}
