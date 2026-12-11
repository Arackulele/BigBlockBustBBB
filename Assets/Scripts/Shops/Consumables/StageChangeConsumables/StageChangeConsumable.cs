using System.Collections.Generic;
using UnityEngine;

public abstract class StageChangeConsumable : Consumable
{
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.StageChangeConsumable; }


    public virtual (Stage, int) ChangeWeight() { return (null, 0); }

    public override void OnDrop(Vector2 pos)
    {
        Vector2Int origin = GameBoard.instance.ClosestBlock(pos);

        //LevelProgression.instance.StageIndex;

        UsedUp();
    }
}
