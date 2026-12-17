using UnityEngine;

public class MoneyIncreaseConsumable : Consumable
{
    public override Rarity rarity { get => Rarity.Epic; }

    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.Anywhere; }


    
    public override string name => "Twice gilded edible gold";

    public override string description() => "Use to gain 10% more money this run, but lose 10% luck.";

    public override void OnDrop(Vector2 pos)
    {
        ScoreManagement.Instance.BaseLuck -= 0.1f;
        ScoreManagement.Instance.BaseMoneyMult += 0.1f;
        UsedUp();
    }
}
