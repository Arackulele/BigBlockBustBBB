using UnityEngine;

public class ConsumableVisual : DraggableObject
{
    
    public TMPro.TextMeshPro name;
    public TMPro.TextMeshPro desc;
    public TMPro.TextMeshPro price;

    public GameObject pulloutMenu;
    
    public enum PlacementType
    {
        Anywhere,
        OnBoard,
        OnBlockArea,
        
        OnUpgrade,
        OnConsumable,
        StageChangeConsumable
    }

    public PlacementType type;


    public bool IsShop = false;

    
    public void Start()
    {
        Awake();
        if (IsShop)
        {
            price.gameObject.SetActive(true);
            price.text = Consumable.price().ToString();
        }
    }

    public Consumable Consumable;
    
    void FixedUpdate()
    {
        name.text = Consumable.name;
        desc.text = Consumable.description();
    }


    protected override bool TryGetValidDropPosition(out Vector2 validPosition)
    {
        validPosition = transform.position;
        ItemPackInventory pack = GetComponentInParent<ItemPackInventory>();
        if ( Consumable == null || GameManager.Instance == null ||
            ScoreManagement.Instance == null || GameManager.Instance.consumableArea == null)
        {
            return false;
        }
        
        if (!IsShop || pack != null)
        {
            if (!Consumable.CanUse()) return false;
            if (pack != null)
            {
                Collider2D packArea = pack.GetComponent<Collider2D>();
                if (packArea != null && packArea.OverlapPoint(transform.position)) return false;
            }
            Collider2D consumableAreaCollider = GameManager.Instance.consumableArea.GetComponent<Collider2D>();
            if (consumableAreaCollider != null && consumableAreaCollider.OverlapPoint(transform.position) &&
                GameManager.Instance.Consumables.Count < GameManager.Instance.MaxConsumables)
                return true;
            
            switch (type)
            {
                default: case PlacementType.Anywhere:
                    if (consumableAreaCollider != null &&
                        !consumableAreaCollider.OverlapPoint(transform.position)) return true;
                break;
                case PlacementType.OnBoard:
                    Collider2D boardCollider = GameBoard.instance.GetComponent<Collider2D>();
                    if (boardCollider != null &&
                        boardCollider.OverlapPoint(transform.position)) return true;
                    break;
                case PlacementType.OnBlockArea:
                    Collider2D blockareacollider = BlockPlacementArea.instance.GetComponent<Collider2D>();
                    if (blockareacollider != null &&
                        blockareacollider.OverlapPoint(transform.position) &&
                        BlockPlacementArea.instance.HasBlockAt(transform.position)) return true;
                    break;
                
            }

            return false;
        }


        Collider2D shopConsumableArea = GameManager.Instance.consumableArea.GetComponent<Collider2D>();
        return shopConsumableArea != null &&
               shopConsumableArea.OverlapPoint(transform.position) &&
               ScoreManagement.Instance.UnspentScore >= Consumable.price() &&
               GameManager.Instance.Consumables.Count < GameManager.Instance.MaxConsumables;
    }

    protected override void OnPlace(Vector2 validPosition)
    {
        ItemPackInventory pack = GetComponentInParent<ItemPackInventory>();
        if (pack != null)
        {
            Collider2D inventoryArea = GameManager.Instance.consumableArea.GetComponent<Collider2D>();
            if (inventoryArea != null && inventoryArea.OverlapPoint(validPosition))
                pack.TryTake(Consumable, gameObject);
            else if (pack.TryConsumeFromPack(gameObject))
                Consumable.OnDrop(validPosition);
            if (pulloutMenu != null) pulloutMenu.SetActive(false);
        }
        else if (IsShop && GameManager.Instance.AddConsumable(Consumable))
        {
            ScoreManagement.Instance.UnspentScore -= Consumable.price();
            foreach (GameModifier u in GameManager.Instance.GameModifiers())        { 
                u.OnItemPurchased(Consumable);
            }
            Destroy(gameObject);
        }
        else if (!IsShop)
        {
            Consumable.OnDrop(validPosition);
            if (this != null && gameObject != null) pulloutMenu.SetActive(false);
        }
    }

    protected override void OnStartDragging()
    {
        //ToDo: For consumables dropped on upgrade, should swap to upgrade area instead when using but only if they arent marked as shop
        if (!GameManager.Instance.consumableArea.gameObject.activeInHierarchy) GameManager.Instance.areaswitcher.Switch();
        if (pulloutMenu != null) pulloutMenu.SetActive(true);
    }

    protected override void OnCancelDragging()
    {
        if (pulloutMenu != null) pulloutMenu.SetActive(false);
    }

    protected override void OnStopDragging()
    {
        if (pulloutMenu != null) pulloutMenu.SetActive(false);
    }

    protected override bool TryHandleSpecialDrop()
    {
        if (GetComponentInParent<ItemPackInventory>() != null) return false;
        ShopItemInventory inventory = GetComponentInParent<ShopItemInventory>();
        return inventory != null && inventory.TryReorder(gameObject, transform.position);
    }
}
