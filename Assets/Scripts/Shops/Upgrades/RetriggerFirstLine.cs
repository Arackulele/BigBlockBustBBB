using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RetriggerFirstLine : Upgrade
{

    public override Rarity rarity { get => Rarity.Rare; }
    
    public override string name => "Retro CD";

    public override string description() => "Every turn, the first line clear is immediately retriggered.";

    private bool Available = true;

    public override float LineClearModifier(List<Vector2Int> clearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc)
    {
        if (Available)
        {
            Available = false;
            OnActivate();
            GameManager.Instance.StartCoroutine(Retrigger(clearedBlocks));

        }
        return 0;
    }

    private IEnumerator Retrigger(List<Vector2Int> placeBlocks)
    {
        yield return new WaitForSeconds(0.1f);

        foreach (Vector2Int block in placeBlocks)
        {
            GameBoard.instance.SetBlockSimple(block);
            yield return new WaitForSeconds(0.04f);
        }
        
        GameBoard.instance.ClearBoard();
    }

    public override void OnTurnPassed(int turn)
    {
        Available = true;
    }
}