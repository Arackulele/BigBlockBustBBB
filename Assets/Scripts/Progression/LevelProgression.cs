using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgression : MonoBehaviour
{


    [SerializeField] private TextMeshProUGUI TurnText;
    
    public static LevelProgression instance;

    [HideInInspector]
    public float ScoreReq = 500;
    
    [HideInInspector]
    public int CurrentStage = 1;
    
    [HideInInspector]
    public int CurrentLayer = 1;
    
    [HideInInspector]
    public int CurrentTurn = 0;
    
    public Type previousStage;
    
    public List<Stage> StageIndex =
        new List<Stage>()
        {
            new DefaultStage(),
            new SandsStage(),
            new HillsStage(),
            new ValleyStage(),
            new OceanStage(),
            new GardensStage(),
            new ForestStage(),
            new DarkStage(),
            new WinterStage(),
            
            new WoodBlockStage(),
            new OreStage(),
            new MossStage(),
            new MountainStage(),
            new MarbleStage(),
            new CircuitStage(),
            new DiamondStage()
        };

    private void Update()
    {
        TurnText.text = "Turn " + CurrentTurn + "/" + GameManager.Instance.TurnLimit;
        
        if (CurrentTurn > GameManager.Instance.TurnLimit)
        {
            if (LayerProgression.Instance.GetCurrentEvent() == EventType.BonusStage) GameManager.Instance.WonStage();
            else GameManager.Instance.EndRun();
        }
    }

    public void CheckIfWonStage()
    {
        bool notinshop = ShopManager.instance == null || !ShopManager.instance.active;
        
        if (ScoreReq <= ScoreManagement.Instance.Score && notinshop && LayerProgression.Instance.GetCurrentEvent() != EventType.BonusStage) GameManager.Instance.WonStage();
    }

    private void Awake()
    {
        instance = this;
        
        foreach (Stage stage in StageIndex)
        {
            switch (stage.rarity)
            {
                case Rarity.Common: CommonStage.Add(stage); break;
                case Rarity.Rare: RareStage.Add(stage); break;
                case Rarity.Epic: EpicStage.Add(stage); break;
            }
        }
    }
    
    //ToDo: THis is also duplicate code from the shops, randomly selecting from rarity should just be its own helper tool for these types
    List<Stage> CommonStage = new List<Stage>();
    List<Stage> RareStage = new List<Stage>();
    List<Stage> EpicStage = new List<Stage>();

    public float RareChance = 33f;
    public float EpicChance = 3f;

    public Stage SelectNewStage(bool resetPrevious = true)
    {
        Type previousStageType = GameManager.Instance?.CurrentStage?.GetType();
        Stage selected;

        if (UnityEngine.Random.Range(0f, 100f) * 
                ScoreManagement.Instance.LuckModifier()
                    <= RareChance) selected = RareStage.GetRandomItem();
        //else if (UnityEngine.Random.Range(0f, 100f) <= EpicChance) selected = EpicStage.GetRandomItem();
        else selected = CommonStage.GetRandomItem();

        selected ??= StageIndex.GetRandomItem();
        
        if (selected != null && selected.GetType() == previousStageType)
        {
            List<Stage> alternatives = StageIndex.FindAll(stage =>
                stage != null && stage.GetType() != previousStageType);
            selected = alternatives.GetRandomItem();
        }

        previousStage = previousStageType;
        if (resetPrevious) previousStage = null;

        //This is hacky and a little weird tbh
        return selected == null
            ? null
            : (Stage)Activator.CreateInstance(selected.GetType());
    }
}
