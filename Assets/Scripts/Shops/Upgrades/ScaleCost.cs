using UnityEngine;

public class ScaleCost : Upgrade
{

    public override Rarity rarity { get => Rarity.Common; }
    
    public override string name => "Baseball Card";

    public override string description() => "After winning a stage, the sell value of this increases by 10%. Caps out at 400.";


    //Consistent Sell value so the upgrade cost variance doesnt matter.
    private float sellValue = 10f;

    public override double price() => sellValue * 2f;

    public override void OnStageCleared()
    {
        OnActivate();
        sellValue = Mathf.Min(sellValue * 1.1f, 400f);
        Visual.UpdatePrices();
    }


}
