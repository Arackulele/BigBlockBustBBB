using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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
    
    public Dictionary<Stage, int> StageIndex =
        new Dictionary<Stage, int>()
        {
            {new DefaultStage(), 10},
            {new SandsStage(), 10},
            {new HillsStage(), 10},
            {new ValleyStage(), 10},
            {new OceanStage(), 10},
            {new GardensStage(), 10},
            {new ForestStage(), 10},
            {new DarkStage(), 10},
            {new WinterStage(), 10},
        };

    public Dictionary<Stage, int> RareStageIndex =
        new Dictionary<Stage, int>()
        {

            { new WoodBlockStage(), 10 },
            { new OreStage(), 10 },
            { new MossStage(), 10 },
            { new MountainStage(), 10 },
            { new MarbleStage(), 10 },
            { new CircuitStage(), 10 },
            { new DiamondStage(), 10 },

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
    }


    public float RareChance = 33f;

    public Stage SelectRandomStageFromAllStages()
    {
        List<Stage> stages = new List<Stage>();

        foreach (KeyValuePair<Stage, int> item in StageIndex)
        {
            if (item.Value > 0) stages.Add(item.Key);
        }

        foreach (KeyValuePair<Stage, int> item in RareStageIndex)
        {
            if (item.Value > 0) stages.Add(item.Key);
        }

        Stage selected = stages.GetRandomItem();
        return selected == null
            ? null
            : (Stage)Activator.CreateInstance(selected.GetType());
    }

    public Stage SelectNewStage(bool resetPrevious = true)
    {
        Type previousStageType = GameManager.Instance?.CurrentStage?.GetType();
        Dictionary<Stage, int> pool;

        if (UnityEngine.Random.Range(0f, 100f) * 
                ScoreManagement.Instance.LuckModifier()
                    <= RareChance) pool = RareStageIndex;
        else pool = StageIndex;

        List<Stage> FinalIndex = new List<Stage>();

        foreach (KeyValuePair<Stage, int> item in pool)
        {
            for (int i = 0; i < item.Value; i++) FinalIndex.Add(item.Key);
        }
        Stage Selected = FinalIndex.GetRandomItem();
        
        
        
        if (Selected != null && Selected.GetType() == previousStageType)
        {
            List<Stage> alternatives = FinalIndex.FindAll(stage =>
                stage != null && stage.GetType() != previousStageType);
            Selected = alternatives.GetRandomItem();
        }

        previousStage = previousStageType;
        if (resetPrevious) previousStage = null;

        //This is hacky and a little weird tbh
        return Selected == null
            ? null
            : (Stage)Activator.CreateInstance(Selected.GetType());
    }
}
