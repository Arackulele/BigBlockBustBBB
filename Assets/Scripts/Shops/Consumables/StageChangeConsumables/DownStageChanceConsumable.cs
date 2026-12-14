using System.Collections.Generic;
using UnityEngine;

public abstract class DownStageChanceConsumable : StageChangeConsumable
{
    
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.StageChangeConsumable; }

    public override string name => "Newspaper";

    public override string description() => selected.name + " is 30% less likely to appear.";
    public override Rarity rarity => Rarity.Common;

    private Stage selected = LevelProgression.instance.SelectRandomStageFromAllStages();

    public override Dictionary<Stage, int> ChangeWeight()
    {
        return new Dictionary<Stage, int>()
        {
            {selected, -3}
        };
    }
    
}
