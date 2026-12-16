using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class StageItemPack : ItemPack
{
    public override float baseprice => 15;
    
    public override string name => "Stage Pack";
    
    public override List<ShopItem> Contains => new List<ShopItem>()
    {
        new DownStageChanceConsumable(),
        new LessRareStagesConsumable(),
        new MoreRareStagesConsumable(),
        new RemoveStageFromPoolConsumable(),
        new UpStageChanceConsumable(),
        new AddRerollBigConsumable(),
        new AddRerollConsumable(),
        new DownStageChanceMassConsumable(),
        new UpStageChanceBigConsumable(),
        new UpStageChanceMassConsumable(),

    };

    public override int ItemCount => 4;

    public override int SelectionCount => 1;
    
}
