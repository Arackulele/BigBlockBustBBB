using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class ItemPack : ShopItem
{
    public override float baseprice => 15;

    public override Rarity rarity => Rarity.Base;

    public virtual List<ShopItem> Contains => new List<ShopItem>();

    public virtual int ItemCount => 1;

    public virtual int SelectionCount => 1;
    
    List<ShopItem> CommonConsumables = new List<ShopItem>();
    List<ShopItem> RareConsumables = new List<ShopItem>();
    List<ShopItem> EpicConsumables = new List<ShopItem>();

    public void OnPurchased()
    {
        List<ShopItem> selectedItems = new List<ShopItem>();
        for (int i = 0; i < ItemCount; i++)
        {
            ShopItem item = SelectItem();
            if (item != null) selectedItems.Add(item);
        }

        ShopManager.instance.ItemPackInventory.OpenPack(selectedItems, SelectionCount);
    }
    
    public float RareChance()
    {
        float x = LevelProgression.instance.CurrentStage;
        x *= ScoreManagement.Instance.LuckModifier();
        return (float)math.min(40, 8 + x);
    } 
    
    public float EpicChance()
    {
        float x = LevelProgression.instance.CurrentStage;
        x *= ScoreManagement.Instance.LuckModifier();
        return (float)math.min(14, 0.3 + x * x/20 );
    } 
    
    public ShopItem SelectItem()
    {
        ShopItem selected;

        if (UnityEngine.Random.Range(0f, 100f) <= RareChance()) selected = RareConsumables.GetRandomItem();
        else if (UnityEngine.Random.Range(0f, 100f) <= EpicChance()) selected = EpicConsumables.GetRandomItem();
        else selected = CommonConsumables.GetRandomItem();

        return selected == null
            ? null
            : (ShopItem)Activator.CreateInstance(selected.GetType());
    }
    
    public ItemPack()
    {
        foreach (ShopItem item in Contains)
        {
            switch (item.rarity)
            {
                case Rarity.Common: CommonConsumables.Add(item); break;
                case Rarity.Rare: RareConsumables.Add(item); break;
                case Rarity.Epic: EpicConsumables.Add(item); break;
            }
        }
        
    }

    public override float Cost()
    {
        float finalprice = baseprice + UnityEngine.Random.Range(5, 10);
        return finalprice;
    }
    
}
