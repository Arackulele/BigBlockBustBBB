using System.Collections.Generic;
using UnityEngine;

public class UpStageChanceBigConsumable : StageChangeConsumable
{
    public override string name => "Compass";

    public override string description() => selected.name + " is thrice as likely to appear.";
    public override Rarity rarity => Rarity.Epic;

    private Stage selected = LevelProgression.instance.SelectRandomStageFromAllStages();

    public override Dictionary<Stage, int> ChangeWeight()
    {
        return new Dictionary<Stage, int>()
        {
            {selected, 20}
        };
    }
    
}
