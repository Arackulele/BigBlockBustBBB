using System;
using UnityEngine;
using System.Collections;
using TMPro;

public class PurchaseItemPackStages : MonoBehaviour
{
    //Generisize this class later
    private ItemPack pack;
    
    [SerializeField] private TextMeshProUGUI ButtonText;


    private void OnEnable()
    {
        pack = new StageItemPack();
        ButtonText.text = pack.name + ":" + + pack.price() + " $";
    }

    public void Onpurchase()
    {
        if (!ShopManager.instance.ItemPackInventory.isActiveAndEnabled && ScoreManagement.Instance.SpendMoney(pack.price()))
        {
            pack.OnPurchased();
        }
    }
}
