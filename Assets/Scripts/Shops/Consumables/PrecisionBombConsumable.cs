using System.Collections.Generic;
using UnityEngine;

public class PrecisionBombConsumable : Consumable
{
    public override Rarity rarity { get => Rarity.Rare; }
    
    public override ConsumableVisual.PlacementType Placement { get => ConsumableVisual.PlacementType.OnBoard; }
    
    public override string name => "Chocolate Candy";

    public override string description() => "Place on a Tile on the Board to remove only that tile. Uses Left: " + uses;

    private int uses = 5;
    
    public override void OnDrop(Vector2 pos)
    {
        Vector2Int origin = GameBoard.instance.ClosestBlock(pos);

        GameBoard.instance.ClearBlockAtPos(origin);
        
        GameBoard.instance.ClearBoard();

        uses--;
        if (uses < 1)UsedUp();
    }
    
}
