using System.Collections.Generic;
using UnityEngine;

public abstract class RemoveStageFromPoolConsumable : StageChangeConsumable
{
    
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.StageChangeConsumable; }

    public override string name => "No fly list";

    public override string description() => selected.name + " is banished from the Stage Pool and won't appear again.";
    public override Rarity rarity => Rarity.Epic;

    private Stage selected = LevelProgression.instance.SelectRandomStageFromAllStages();

    public override Dictionary<Stage, int> ChangeWeight()
    {
        return new Dictionary<Stage, int>()
        {
            {selected, -999}
        };
    }
    
}
