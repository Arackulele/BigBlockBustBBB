using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RowClearingBoss : BossStage
{
    public override string name => "Row-dy Ronny";

    public override string ScoreConditionDesc() => "Ronny only takes damage from Row clears.";

    public override string AttackDesc() => "A random column on the board becomes unbreakable.";

    public override double pointsmod => 1;

    public override int AttackCooldown => 2;

    public override Theme Theme { get => AssetLoader.Instance.DefaultStage_Theme; }

    private List<Vector2Int> currentunbreakable = new List<Vector2Int>();

    public override bool ScoreCondition()
    {
        return ScoreManagement.Instance != null
            && ScoreManagement.Instance.CurrentScoreGainType == ScoreGainType.LineClear
            && ScoreManagement.Instance.CurrentClearCountRows > 0;
    }

    public override void Attack()
    {
        if (currentunbreakable.Count > 0)
        {
            foreach (Vector2Int i in currentunbreakable) GameBoard.instance.GetBlockInterfaceAtPosition(i).IsUnclearable = false;
            GameBoard.instance.ClearBoard();
        }
        currentunbreakable.Clear();

        //this is definetly less efficient than just getting the boards y value but it isnt prone to off by one errors i guess
        int x = GameBoard.instance.GetRandomPosition(false).x;

        for (int y = 0; y < GameBoard.instance.GridMap.GetLength(1); y++)
        {
            Vector2Int Vec = new Vector2Int(x, y);
            GameBoard.instance.SetBlockUnclearable(Vec);
            currentunbreakable.Add(Vec);
        }
    }
}
