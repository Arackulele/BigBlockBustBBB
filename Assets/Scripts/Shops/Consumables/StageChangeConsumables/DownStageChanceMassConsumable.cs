using System.Collections.Generic;
using UnityEngine;

public class DownStageChanceMassConsumable : StageChangeConsumable
{
    public override string name => "Crisis Report";

    public override string description() => selected.name + ", " +
                                            selected2.name + ", " +
                                            selected3.name + " are 20% less likely to appear.";
    public override Rarity rarity => Rarity.Rare;

    private Stage selected = LevelProgression.instance.SelectRandomStageFromAllStages();
    private Stage selected2 = LevelProgression.instance.SelectRandomStageFromAllStages();
    private Stage selected3 = LevelProgression.instance.SelectRandomStageFromAllStages();


    public override Dictionary<Stage, int> ChangeWeight()
    {
        return new Dictionary<Stage, int>()
        {
            {selected, -20},
            {selected2, -20},
            {selected3, -20}
        };
    }
    
}
