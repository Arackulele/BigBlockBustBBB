using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class UpgradeShop : UpgradeInventory
{
    //consider a more beautiful way to handle this
    public List<Upgrade> UpgradeIndex =
        new List<Upgrade>()
        {
            new AlwaysGainLow(),
            new ColumnClearBonus(),
            new ComboPayoutBonus(),
            new GlobalLowMultBonus(),
            new MoneyMultBonus(),
            new RowClearBonus(),
            new LowMultMoney(),
            new PlacedBlocksMultiplier(),
            new TreasureChest(),
            new GainTomatoMultReset(),
            new TurnPassMoney(),
            new IncreaseConsumables(),
            new ConsumableUsedPoints(),
            new GainMultTemp(),
            new GainScoreRisk(),
            new KeepCombo(),
            new ScaleMultClears(),
            new BoardClearScale(),
            new GainScoreBigBlocks(),
            new GainDiscard(),
            new SafetyNetScore(),
            new TetrominoBlocks(),
            new ColumnPointScale(),
            new RowMultScale(),
            new AlwaysGainHigh(),
            new FarmEpicConsumable(),
            new FarmEpicUpgrade(),
            new ComboLineMultiplier(),
            new UpgradeSlotCostMoney(),
            new RemoveDiagonals(),
            new GainMoneySingleBlock(),
            new AddFullLines(),
            new AddSingleBlocks(),
            new AddMultEarly(),
            new ScaleCost(),
            new RetriggerFirstLine(),
            new GainFruitTurn(),
            new GainLuck(),
            new GainScoreRareStage(),
            new GainLuckTemp(),
            new TurnSpecificMult(),
            new GainRerollBoardClear(),
            new GainRerollPermanent(),
            new HoldEpicConsumables()
        };
    
    public List<Upgrade> CommonUpgrades = new List<Upgrade>();
    public List<Upgrade> RareUpgrades = new List<Upgrade>();
    public List<Upgrade> EpicUpgrades = new List<Upgrade>();

    public float RareChance()
    {
        float x = LevelProgression.instance.CurrentStage;
        x *= ScoreManagement.Instance.LuckModifier();
        return (float)math.min(50, 4.2 + x/2 + ((x*x)/9));
    } 
    
    public float EpicChance()
    {
        float x = LevelProgression.instance.CurrentStage;
        x *= ScoreManagement.Instance.LuckModifier();
        return (float)math.min(35, 0.5 + ((x*x)/42));
    } 
    
    public List<Upgrade> Upgrades = new List<Upgrade>();


    
    protected override void PopulatebyList()
    {
        
        for(int c = ShopManager.instance.ShopAmount; c > 0; c--)
        {
            Upgrade potential = SelectUpgrade(Upgrades);
            if (potential != null )Upgrades.Add(potential);
        }
        
        Debug.Log("Amount of shop upgrades rendering:" +  Upgrades.Count);
        Populate(Upgrades, true);
    }

    private Upgrade SelectUpgrade(List<Upgrade> excluded)
    {
        Upgrade Selected = null;
        bool Completed = false;
        int max = 0;
        
        while (!Completed && max < 10)
        {
            if (UnityEngine.Random.Range(0f, 100f) <= RareChance()) Selected = RareUpgrades.GetRandomItem();
            else if (UnityEngine.Random.Range(0f, 100f) <= EpicChance()) Selected = EpicUpgrades.GetRandomItem();
            else Selected = CommonUpgrades.GetRandomItem();

            if (!excluded.Contains(Selected) && !GameManager.Instance.Perks.Contains(Selected) && Selected != null) Completed = true;
            else Selected = null; 
            max++;
        }
        Selected?.ResetPrice();
        return Selected;
    }
    
    public Upgrade GetUpgradeOfRarity(Rarity rarity)
    {
        Upgrade selected;

        switch (rarity)
        {
            default:
            case Rarity.Common:
                selected = CommonUpgrades.GetRandomItem();
                break;
            case Rarity.Rare:
                selected = RareUpgrades.GetRandomItem();
                break;
            case Rarity.Epic:
                selected = EpicUpgrades.GetRandomItem();
                break;
        }

        return selected;
    }

    private void Awake()
    {
        foreach (Upgrade upgrade in UpgradeIndex)
        {
            switch (upgrade.rarity)
            {
                case Rarity.Common: CommonUpgrades.Add(upgrade); break;
                case Rarity.Rare: RareUpgrades.Add(upgrade); break;
                case Rarity.Epic: EpicUpgrades.Add(upgrade); break;
            }
            
            
        }
        
        Debug.Log("Upgrade Count Breakdown: " +
                  "\n Common Upgrades:" +  CommonUpgrades.Count +
                  "\n Rare Upgrades:" +  RareUpgrades.Count +
                  "\n Epic Upgrades:" +  EpicUpgrades.Count +
                  "\n Total Upgrades:" +  Upgrades.Count
                  );
    }
}
