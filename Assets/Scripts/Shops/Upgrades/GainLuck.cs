using System.Collections.Generic;
using UnityEngine;

public class GainLuck : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Bent Horseshoe";

    public override string description() =>
        "Gain 20% Luck.";

    public override float LuckModifier()
    {
        return 0.2f;
    }
}