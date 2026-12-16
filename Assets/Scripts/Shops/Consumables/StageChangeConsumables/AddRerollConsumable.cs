using System.Collections.Generic;
using UnityEngine;

public class AddRerollConsumable : StageChangeConsumable
{
    
    public override string name => "Sick day request form";

    public override string description() => "Gain 2 Rerolls.";
    public override Rarity rarity => Rarity.Common;
    
    public override void OnDrop(Vector2 pos)
    {
        StageReroller.instance.RerollCount+=2;
        UsedUp();
    }
}
