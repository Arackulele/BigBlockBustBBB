using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class BonusStage : Stage
{

    public override int ScoreReq()
    {
        return 0;
    }

    public override void OnAdded()
    {
        LevelProgression.instance.CurrentTurn += (int)LevelProgression.instance.CurrentTurn/2;
    }
}
