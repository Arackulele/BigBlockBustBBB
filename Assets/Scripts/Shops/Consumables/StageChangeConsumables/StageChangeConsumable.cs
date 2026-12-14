using System.Collections.Generic;
using UnityEngine;

public abstract class StageChangeConsumable : Consumable
{
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.StageChangeConsumable; }


    public virtual Dictionary<Stage, int> ChangeWeight() { return new Dictionary<Stage, int>(); }

    public override void OnDrop(Vector2 pos)
    {
        LevelProgression progression = LevelProgression.instance;
        foreach (KeyValuePair<Stage, int> change in ChangeWeight())
        {
            ApplyWeightChange(progression.StageIndex, change.Key, change.Value);
            ApplyWeightChange(progression.RareStageIndex, change.Key, change.Value);
        }

        UsedUp();
    }

    private static void ApplyWeightChange(Dictionary<Stage, int> weights, Stage target, int amount)
    {
        if (target == null) return;

        foreach (Stage stage in weights.Keys)
        {
            if (stage.GetType() != target.GetType()) continue;

            weights[stage] += amount;
            return;
        }
    }
}
