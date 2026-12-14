using System.Collections.Generic;
using UnityEngine;

public class RotateBlockConsumable : Consumable
{
    public override Rarity rarity { get => Rarity.Rare; }
    
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.OnBlockArea; }
    
    public override string name => "Stick of Gum";

    public override string description() => "Use on a block in hand to rotate it clockwise. Uses Left: " + uses;

    private int uses = 3;
    
    public override void OnDrop(Vector2 pos)
    {
        if (BlockPlacementArea.instance != null &&
            BlockPlacementArea.instance.RotateBlockAt(pos))
        {
            uses--;
            if (uses < 1)UsedUp();

        }
    }
    
}
