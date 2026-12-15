using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

public class ItemPack : ShopItem
{
    public override float baseprice => 15;

    public override Rarity rarity => Rarity.Base;
    
    public virtual List<GameModifier> ChangeWeight =>  new List<GameModifier>();


    public override float Cost()
    {
        float finalprice = baseprice + UnityEngine.Random.Range(5, 10);
        return finalprice;
    }
    
}
