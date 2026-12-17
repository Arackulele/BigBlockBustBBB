using System.Collections.Generic;
using UnityEngine;

public class GainRerollPermanent : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Train Ticket";

    public override string description() => "Gain 1 additional reroll at the end of a stage.";
    
    public override void OnAdded()
    {
        StageReroller.instance.RerollRefresh++;
        OnActivate();
    }
    
    public override void OnRemoved()
    {
        StageReroller.instance.RerollRefresh--;
        OnActivate();
    }
}
