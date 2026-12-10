using System.Collections.Generic;
using UnityEngine;

public class GainFruitTurn : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Organic Fertilizer";

    public override string description() => "Upon reaching turn 5, 10 and 12 of a stage, gain a random fruit consumable.";

    public override void OnTurnPassed(int turn)
    {
        if (turn == 4 || turn == 9 || turn == 11)
        {
            List<Consumable> fruitchoices = new List<Consumable>()
            {
                new GainScoreConsumable(),
                new GainScoreConsumableBig(),
                new GainScoreConsistentConsumable(),
                new GainScoreRawConsumable(),
            };
            GameManager.Instance.AddConsumable(fruitchoices.GetRandomItem());
            OnActivate();
        }
    }
}
