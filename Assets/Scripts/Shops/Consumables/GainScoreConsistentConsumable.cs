using UnityEngine;

public class GainScoreConsistentConsumable : Consumable
{
    //Not available in the shop
    public override Rarity rarity { get => Rarity.Common; }

    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.Anywhere; }


    public override string name => "Banana";

    public override string description() => "Use to get 200 Score, affected by mult. 1/4 chance to do nothing instead.";

    public override void OnDrop(Vector2 pos)
    {
        if (Random.Range(0, 100) >= 25)ScoreManagement.Instance.AddScore(200);
        UsedUp();
    }
}
