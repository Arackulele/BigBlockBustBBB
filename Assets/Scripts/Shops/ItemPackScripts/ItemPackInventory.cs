using System.Collections.Generic;
using UnityEngine;

public class ItemPackInventory : ShopItemInventory
{
    [HideInInspector] public List<ShopItem> Items = new();
    [HideInInspector] public int ItemsToTake = 1;

    public List<GameObject> PackVisuals = new();
    protected override List<GameObject> ItemVisuals => PackVisuals;
    public int ItemsTaken { get; private set; }
    public bool IsDepleted => ItemsTaken >= Mathf.Max(0, ItemsToTake);

    protected override void PopulatebyList()
    {
        if (IsDepleted) return;
        Populate(Items, false);
    }

    public void OpenPack(IReadOnlyList<ShopItem> items, int itemsToTake)
    {
        ItemsTaken = 0;
        ItemsToTake = Mathf.Max(0, itemsToTake);
        Items.Clear();
        if (items != null) Items.AddRange(items);
        gameObject.SetActive(true);
        UpdateArea();
    }

    public bool TryTake(ShopItem item, GameObject visual)
    {
        if (item == null || IsDepleted || !PackVisuals.Contains(visual)) return false;
        bool added = item is Consumable consumable
            ? GameManager.Instance.AddConsumable(consumable)
            : item is Upgrade upgrade && GameManager.Instance.AddUpgrade(upgrade);
        if (!added) return false;

        CompleteTake(visual);
        return true;
    }

    public bool TryConsumeFromPack(GameObject visual)
    {
        if (IsDepleted || !PackVisuals.Contains(visual)) return false;
        CompleteTake(visual);
        return true;
    }

    private void CompleteTake(GameObject visual)
    {
        PackVisuals.Remove(visual);
        Destroy(visual);
        if (visual.GetComponent<UpgradeVisual>() != null)
        {
            if (ItemsToTake <= ItemsTaken + 3) ItemsTaken += 3;
            else return;
        }
        else ItemsTaken++;
        if (IsDepleted)
        {
            foreach (GameObject remaining in PackVisuals)
                if (remaining != null) Destroy(remaining);
            PackVisuals.Clear();
            gameObject.SetActive(false);
        }
    }
}
