using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManagement : MonoBehaviour
{
    
    [SerializeField]
    private GameObject ScoreGiverPrefab;
    
    [SerializeField]
    private GameObject MoneyGiverPrefab;


    [SerializeField]
    private GameObject MultVisualPrefab;
    
    

    public static ScoreManagement Instance;

    public int Score;

    public float BaseMoneyMult = 1;

    public double UnspentScore;

    public int Combo = 1;

    public float BaseLuck = 1;
    public float LuckModifier()
    {
        float l = BaseLuck;
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            Debug.Log($"Upgrade: {(u == null ? "NULL" : u.ToString())}");
            l += u.LuckModifier();
        }
        return l;
    }
    
    public float MoneyModifier()
    {
        float m = BaseMoneyMult;
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            Debug.Log($"Upgrade: {(u == null ? "NULL" : u.ToString())}");
            m += u.MoneyModifier();
        }
        return m;
    }


    
    public ScoreGainType CurrentScoreGainType { get; private set; } = ScoreGainType.Misc;
    public int CurrentClearCountRows { get; private set; }

    private void Awake()
    {
        Instance = this;
    }


    public double GetMult()
    {
        double mult = Combo * GameManager.Instance.GlobalMultiplier;
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            mult += u.GlobalPointsMultiplier();
        }
        return mult;
    }

    public void AddScore(int amount, Vector2 pos = new Vector2())
    {
        amount = (int)(amount * GetMult());
        PutScore(amount, pos);
    }
    
    public void AddRawScore(int amount, Vector2 pos = new Vector2())
    {
        PutScore(amount, pos);
    }
    
    public void AddScoreNegative(int amount, Vector2 pos = new Vector2())
    {
        ChangeScore(-amount, pos);
    }

    public void ClearLine(int amount, List<Vector2Int> ClearedBlocks, int clearCountRows, int clearCountCollumns, int clearCountMisc, Vector2 pos = new Vector2())
    {
        amount = (int)(amount * GetMult());
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            amount = (int)(amount * (u.LineClearModifier(ClearedBlocks, clearCountRows, clearCountCollumns, clearCountMisc) + 1));
        }
        
        IncrementMult(pos);
        GameBoard.instance.GettingMult = true;
        ScoreGainType previousType = CurrentScoreGainType;
        int previousRows = CurrentClearCountRows;
        CurrentScoreGainType = ScoreGainType.LineClear;
        CurrentClearCountRows = clearCountRows;
        try
        {
            PutScoreAndMoney(amount, pos);
        }
        finally
        {
            CurrentScoreGainType = previousType;
            CurrentClearCountRows = previousRows;
        }

    }

    public void PlaceBlock(List<Vector2Int> PlacedPositions, UnplacedBlockScript Block, Vector2 pos = new Vector2())
    {
        int amount = 0;
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            Debug.Log($"Upgrade: {(u == null ? "NULL" : u.ToString())}");
            amount += u.BlockPlaceModifier(PlacedPositions, Block);
        }
        amount = (int)(amount * GetMult());
        if (amount > 0)
        {
            PutScore(amount, pos);
        }
    }

    public void IncrementMult(Vector2 pos = new Vector2())
    {
        GameObject g = Instantiate(MultVisualPrefab);
        g.transform.position = Vector2.Lerp(new Vector2(), pos, 0.5f);
        int total = 1;
        
        foreach (GameModifier u in GameManager.Instance.GameModifiers())
        {
            total += u.ComboGainMultiplier();
        }
        Combo+= total;
    }

    private void PutScore(int amount, Vector2 pos = new Vector2())
    {
        ChangeScore(Math.Max(amount, 0), pos);
    }
    
    private void ChangeScore(int amount, Vector2 pos = new Vector2())
    {
        if (amount == 0) return;
        foreach (GameModifier u in GameManager.Instance.GameModifiers()) {
            Debug.Log($"Upgrade: {(u == null ? "NULL" : u.ToString())}");
            amount = u.ScoreGained(amount);
        }
        
        GameObject g = Instantiate(ScoreGiverPrefab);
        g.transform.position = pos;
        g.GetComponent<ScorePoint>().Amount = amount;
    }
    
    
    private void PutScoreAndMoney(int amount, Vector2 pos = new Vector2())
    {
        PutScore(amount, pos);
        PutMoney(amount * 0.1, pos);
    }
    
    public void PutMoney(double amount, Vector2 pos = new Vector2())
    {
        if (amount <= 0) return;
        amount *= MoneyModifier();

        StartCoroutine(PutMoneyPoints(amount, pos));
    }

    private IEnumerator PutMoneyPoints(double amount, Vector2 pos)
    {
        //this is just to make it look satisfying and cool
        int pointCount = amount > 10 ? 10 : (int)Math.Ceiling(amount);
        double amountPerPoint = amount > 10 ? amount / pointCount : 1;

        for (int i = 0; i < pointCount; i++)
        {
            double pointAmount = amount > 10
                ? amountPerPoint
                : Math.Min(1, amount - i);

            GameObject g = Instantiate(MoneyGiverPrefab);
            g.transform.position = pos;
            g.GetComponent<MoneyPoint>().Amount = pointAmount;

            if (i < pointCount - 1)
                yield return new WaitForSeconds(0.06f);
        }
    }

    public void DepleteMult()
    {
        foreach (GameModifier u in GameManager.Instance.GameModifiers())        {
            Debug.Log($"Upgrade: {(u == null ? "NULL" : u.ToString())}");
            u.OnMultReset(Combo);
        }
        Combo = 1;
    }

    public bool SpendMoney(double Amount)
    {
        if (UnspentScore >= Amount)
        {
            UnspentScore -= Amount;
            return true;
        }

        return false;
    }

}
