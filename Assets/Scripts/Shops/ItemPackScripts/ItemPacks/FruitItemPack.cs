using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class FruitItemPack : ItemPack
{
    public override float baseprice => 22;
    
    public override string name => "Gardening Pack";
    
    public override List<ShopItem> Contains => new List<ShopItem>()
    {
        new GainScoreConsumable(),
        new GainScoreConsistentConsumable(),
        new GainScoreConsumableBig(),
        new GainScoreRawConsumable(),
        new GainMultConsumable(),
        new EatMultConsumable(),
        new ComboAddConsumable(),
        new PermaMultConsumable(),
        new GainFruitTurn(),
        new ConsumableUsedPoints(),
        new GainTomatoMultReset(),
        new GainDiscard()
    };

    public override int ItemCount => 5;

    public override int SelectionCount => 3;
    
}
