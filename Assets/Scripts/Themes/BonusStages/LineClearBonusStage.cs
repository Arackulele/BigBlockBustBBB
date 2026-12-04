using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LineClearBonusStage : BonusStage
{
    private int consecutiveLineClears;
    private bool lineClearThisTurn;

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Cookie Bakery";

    public override string description() => "Each consecutive line clear awards more money. A turn without a line clear resets the bonus.";
    
    public override Theme Theme { get => AssetLoader.Instance.SandStage_Theme; }
    
    public override float LineClearModifier(List<Vector2Int> clearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc)
    {
        consecutiveLineClears++;
        lineClearThisTurn = true;

        ScoreManagement.Instance.UnspentScore += consecutiveLineClears * consecutiveLineClears * 5;
        return 0;
    }

    public override void OnTurnPassed(int turn)
    {
        if (!lineClearThisTurn)
        {
            consecutiveLineClears = 0;
        }

        lineClearThisTurn = false;
    }

    public override int BlockPlaceModifier(List<Vector2Int> placedPositions, UnplacedBlockScript block)
    {
        return 0;
    }
}
