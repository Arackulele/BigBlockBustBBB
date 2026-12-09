using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CircuitStage : Stage
{
    public override Rarity rarity { get => Rarity.Rare; }
    
    public override string name => "Inner Circuit";

    public override string description() => "Clearing a Row and Column at once adds +1 Turn. When your combo is reset, lose 10% of current points.";

    public override double pointsmod => 1.2;

    public override Theme Theme { get => AssetLoader.Instance.CircuitStage_Theme; }

    public override float LineClearModifier(List<Vector2Int> clearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc)
    {
        if (clearCountCollumns < 0 && clearCountRows < 0) LevelProgression.instance.CurrentTurn--;
        return 0;
    }

    public override void OnMultReset(int previousMult)
    {
        ScoreManagement.Instance.AddScoreNegative((int)(ScoreManagement.Instance.Score*0.1));
    }
}
