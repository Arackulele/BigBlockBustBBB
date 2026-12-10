using System.Collections.Generic;
using UnityEngine;

public class GainLuckTemp : Upgrade
{

    public override Rarity rarity { get => Rarity.Rare; }
    
    public override string name => "Four Leaf Clover";

    public override string description() =>
        "Gain <color=green>" + Luck * 100 + "</color>% luck, this decreases by 20% every time an epic item is bought.";

    private double Luck = 0.8;

    public override void OnItemPurchased(ShopItem item)
    {
        if (item.rarity == Rarity.Epic)
        {
            Luck -= 0.2;
            OnActivate();
        }
        if (Luck < 0) Luck = 0;
    }

    public override float LuckModifier()
    {
        return (float)Luck;
    }
}