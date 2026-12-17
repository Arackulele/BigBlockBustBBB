using UnityEngine;

public class LuckIncreaseConsumable : Consumable
{
    public override Rarity rarity { get => Rarity.Epic; }

    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.Anywhere; }


    
    public override string name => "Golden Clover";

    public override string description() => "Use to gain 5% additional Luck.";

    public override void OnDrop(Vector2 pos)
    {
        ScoreManagement.Instance.BaseLuck += 0.05f;
        UsedUp();
    }
}
 