using UnityEngine;

public class GainScoreRawConsumable : Consumable
{ 
    public override Rarity rarity { get => Rarity.Common; }

    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.Anywhere; }


    public override string name => "Ripe Pineapple";

    public override string description() => "Use to get 1D20*10 Score, unaffected by mult.";

    public override void OnDrop(Vector2 pos)
    {
        int Range = Random.Range(1, 20);
        if (Range == 1) ScoreManagement.Instance.AddScoreNegative(50);
        else if (Range == 20)
        {
            ScoreManagement.Instance.AddRawScore(200);
            ScoreManagement.Instance.PutMoney(10);
            ScoreManagement.Instance.IncrementMult();
        }
        else ScoreManagement.Instance.AddRawScore(Range * 10);
        UsedUp();
    }
}
