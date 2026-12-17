using System.Collections.Generic;
using UnityEngine;

public abstract class GameModifier : Purchasable
{
    public virtual string name { get; }

    public virtual string description() => "";

    public virtual float LineClearModifier(List<Vector2Int> clearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc) => 0;
    public virtual int BlockPlaceModifier(List<Vector2Int> placedPositions, UnplacedBlockScript block) => 0;
    public virtual float ShopPriceModifier(Purchasable item) => 0;
    public virtual float ScoreReqModifier() => 0;
    public virtual int ComboGainMultiplier() => 0;
    public virtual void OnMultReset(int previousMult) { }
    public virtual void OnTurnPassed(int turn) { }
    public virtual float GlobalPointsMultiplier() => 0;
    public virtual void OnBlocksRefilled() { }
    public virtual List<List<Vector2Int>> ModifyBlockPalette(List<List<Vector2Int>> palette) => palette;
    public virtual void OnAdded() { }
    public virtual void OnRemoved() { }
    public virtual void AfterBlocksPlaced() { }
    public virtual void OnConsumableUsed() { }
    public virtual void OnStageCleared() { }
    public virtual void OnStageStarted(Stage stage) { }
    public virtual int ScoreGained(int amount) => amount;
    public virtual void OnItemPurchased(ShopItem item) { }
    public virtual float LuckModifier() => 0;
    public virtual float MoneyModifier() => 0;



    public virtual List<Vector2Int> GetAdditionalClearableBlocks(bool[,] gridMap) => new List<Vector2Int>();
}
