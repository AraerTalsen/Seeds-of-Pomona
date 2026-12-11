using UnityEngine;

public class PlayerInventory : BasicMenu
{    
    [SerializeField][TextArea] private string deathMsg;
    [SerializeField] private Move_Player move_Player;
    [SerializeField] private EntityStats stats;
    [SerializeField] private EntityOrientation orientation;
    [SerializeField] private TactileSense tactileSense;
    [SerializeField] private PlayerInventoryManager manager;
    public TactileSense TactileSense => tactileSense;
    public EntityStats Stats => stats;
    public Wallet Wallet => manager.Wallet;

    private void Start()
    {
        manager.Initialize(GetComponent<PowerUpHelper>(), CreateEffectContext);
        if(manager.HasDied)
        {
            LogDeathMessage();
        }

        manager.PushItems(8, 1, out _, true);
        manager.PushItems(9, 1, out _, true);
        manager.PushItems(10, 1, out _, true);
        manager.PushItems(11, 1, out _, true);
    }

    public EffectContext CreateEffectContext()
    {
        return new()
        {
          Owner = new()
          {
            Body = gameObject,
            Worldbox = transform.GetChild(0).GetChild(0).gameObject,
            Stats = stats.StatBlock,
            Orientation = orientation,
            TactileSense = TactileSense
          }
        };
    }

    private void Update()
    {
        manager.Tick();
        CheckIfControlUse();
    }

    public void PushItems(int id, int quantity, out int remainder, bool isUniqueInstance = false) => 
        manager.PushItems(id, quantity, out remainder, isUniqueInstance);
    public (int qty, Item item) PullItems(int id, int requestedQty, out int unfulfilled) => manager.PullItems(id, requestedQty, out unfulfilled);
    public InventoryEntry Find(int id) => manager.Find(id);
    public InventoryEntry Find(Item item) => manager.Find(item);
    public InventoryEntry Find(Item.ItemCategory category) => manager.Find(category);
    public int Sum(int id) => manager.Sum(id);
    public int Sum(Item item) => manager.Sum(item);
    public void ClearInventory() => manager.ClearInventory();

    public void TriggerDeath()
    {
        manager.HasDied = true;
    }

    private void LogDeathMessage()
    {
        manager.HasDied = false;
        TextWindowManager.Instance.SetMessage(deathMsg, move_Player);
    }

    private void CheckIfControlUse()
    {
        SelectFromHotbar();
        TryUseTool();
    }
    
    private void SelectFromHotbar()
    {
        KeySelect();
        ScrollSelect();
    }

    private void KeySelect()
    {
        if(Input.anyKeyDown && !Input.GetKey(KeyCode.LeftShift))
        {
            for(int num = 1; num <= manager.HotbarSize; num++)
            {
                if(Input.GetKeyDown(num.ToString()))
                {
                    manager.HotbarSelection = num - 1;
                }
            }
        }
    }

    private void ScrollSelect()
    {
        int scrollDelta = 0 - (int)Input.mouseScrollDelta.y;
        int slotCount = manager.HotbarSize;

        if (scrollDelta != 0 && !Input.GetKey(KeyCode.LeftShift))
        {
            manager.HotbarSelection = (manager.HotbarSelection + scrollDelta) % slotCount;

            if (manager.HotbarSelection < 0)
                manager.HotbarSelection += slotCount;
        }
    }

    private void TryUseTool()
    {
        if(Input.GetMouseButtonDown(1))
        {
            manager.Hotbar.TryUseTool(CreateEffectContext());
        }
    }

    private void OnDisable() => manager.OnDisable();
}
