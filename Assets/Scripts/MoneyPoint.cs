using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class MoneyPoint : MonoBehaviour
{
    public double Amount = 1;

    private Vector2 originalPos;
    private Vector2 goalPos;

    private float LifeTime = -0.24f;

    //Todo: Raaaargh i hate duplicate code :(
    void Start()
    {
        LifeTime += UnityEngine.Random.Range(0.01f, 0.06f);
        transform.GetComponent<TextMeshPro>().text = Amount + "$";
        transform.localScale *= (float)Math.Min(0.6 + (Amount * 0.05) + Random.Range(0.01f, 0.3f),3);
        goalPos = GameObject.Find("MoneyCounterPosition").transform.position;
        originalPos = transform.position;
        
    }

    void Update()
    {
        LifeTime += Time.deltaTime * (1 + Math.Max(0, LifeTime * 5f));
        if (LifeTime > 0) transform.position = Vector2.Lerp(originalPos, goalPos, LifeTime);

        if (LifeTime > 1)
        {
            ScoreManagement.Instance.UnspentScore += Amount;
            Destroy(gameObject);
        }
    }
}
