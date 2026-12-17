using System.Collections.Generic;
using UnityEngine;

public class HoldEpicConsumables : Upgrade
{

    public override Rarity rarity { get => Rarity.Epic; }
    
    public override string name => "Sticker Book";

    public override string description() => "For each epic consumable held, gain +2 mult, +10% $ gained, +5% luck.";

    public override float GlobalPointsMultiplier()
    {
        return EpicConsumablesHeld() * 2;
    }

    public override float LuckModifier()
    {
        return EpicConsumablesHeld() * 0.05f;
    }

    public override float MoneyModifier()
    {
        return EpicConsumablesHeld() * 0.1f;
    }

    private int EpicConsumablesHeld()
    {
        return GameManager.Instance.Consumables.FindAll(consumable => rarity == Rarity.Epic).Count;
    }
}
