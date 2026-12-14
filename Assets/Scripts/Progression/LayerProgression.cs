using System;
using System.Collections.Generic;
using UnityEngine;

public class LayerProgression : MonoBehaviour
{
    public static LayerProgression Instance;

    public List<EventType> CurrentLayer;

    private int CurrentPosition = 0;

    public int Depth = 0;
    
    

    private void Start()
    {
        Instance = this;
        GenerateNewLayer(Depth);
        SelectStageForEvent(CurrentLayer[CurrentPosition]);
    }

    public void GenerateNewLayer(int Depth)
    {
        if (CurrentLayer == null)
        {
            CurrentLayer = new List<EventType>();
        }
        else
        {
            CurrentLayer.Clear();
        }

        int counter = 1;
        int max = 13;

        while (counter <= max)
        {
           //this is probably cleaner as a switch statement, actually maybe not i think the if else looks better
           if (counter == max - 2) CurrentLayer.Add(EventType.BossStage);
           else if (counter == max - 1) CurrentLayer.Add(EventType.BonusStage);
           else if (counter == max) CurrentLayer.Add(EventType.Shop);
           else if (counter == 2) CurrentLayer.Add(EventType.Shop);
           //this will be random event in the future
           else if (counter % 2 == 0) CurrentLayer.Add(EventType.Shop);
           else CurrentLayer.Add(EventType.RegularStage);
            counter++;
        }


    }

    public void NextEvent()
    {
        if (CurrentLayer.Count <= CurrentPosition + 1)
        {
            Depth++;
            EventType completedEvent = CurrentLayer[CurrentPosition];
            CurrentPosition = -1;
            GenerateNewLayer(Depth);
            SwitchEvent(completedEvent, CurrentLayer[0]);
            return;
        }
        
        SwitchEvent(CurrentLayer[CurrentPosition], CurrentLayer[CurrentPosition+1]);
        
    }

    public EventType GetCurrentEvent()
    {
        return CurrentLayer[CurrentPosition];
    }

    private void SwitchEvent(EventType from, EventType to)
    {
        switch (from)
        {
            case EventType.BossStage:
            case EventType.RegularStage:
            case EventType.BonusStage:
                SwitchFromStageHelper();
                 foreach (GameModifier u in GameManager.Instance.GameModifiers())        { 
                    u.OnStageCleared();
                 }
                break;
            case EventType.Shop:
                ShopManager.instance.ExitShop();
                break;
        }

        CurrentPosition++;
        if (from != EventType.Shop && to == EventType.RegularStage)
        {
            SelectStageForEvent(to);
        }
        else if (to == EventType.BossStage || to == EventType.BonusStage)
        {
            SelectStageForEvent(to);
        }

        switch (to)
        {
            case EventType.BossStage:
            case EventType.RegularStage:
            case EventType.BonusStage:
                ShopManager.instance.ExitShop();
                BlockPlacementArea.instance.FillBlocks(true);
                ScoreManagement.Instance.Score = 0;
                LevelProgression.instance.ScoreReq = GameManager.Instance.CurrentStage.ScoreReq();
                GameBoard.instance.EmptyBoard();
                GameManager.Instance.CurrentStage.OnAdded();
                
                foreach (GameModifier u in GameManager.Instance.GameModifiers())        { 
                    u.OnStageStarted(GameManager.Instance.CurrentStage);
                }
                break;
            case EventType.Shop:
                int nextPosition = CurrentPosition + 1;
                if (nextPosition < CurrentLayer.Count && IsStageEvent(CurrentLayer[nextPosition]))
                {
                    SelectStageForEvent(CurrentLayer[nextPosition]);
                }
                ShopManager.instance.GoToShop();
                break;
        }
    }

    private static bool IsStageEvent(EventType eventType)
    {
        return eventType == EventType.RegularStage
               || eventType == EventType.BossStage
               || eventType == EventType.BonusStage;
    }

    private static void SelectStageForEvent(EventType eventType)
    {
        switch (eventType)
        {
            case EventType.RegularStage:
                GameManager.Instance.CurrentStage = LevelProgression.instance.SelectNewStage();
                break;
            case EventType.BossStage:
                GameManager.Instance.CurrentStage = new RowClearingBoss();
                break;
            case EventType.BonusStage:
                GameManager.Instance.CurrentStage = new LineClearBonusStage();
                break;
        }
    }
    private void SwitchFromStageHelper()
    {
        if (!GameManager.Instance.HasModifier<KeepCombo>()) ScoreManagement.Instance.Combo = 1;
        LevelProgression.instance.CurrentTurn = 1;
        LevelProgression.instance.CurrentStage++;
    }
    
}

public enum EventType
{
    Shop,
    
    RegularStage,
    BossStage,
    
    BonusStage
}
