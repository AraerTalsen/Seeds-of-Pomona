public abstract class DragNDropInventory : ItemInventory
{
    protected InventoryDisplay Display { get; set; }
    protected int Capacity { get; set; }

    public virtual void SetSlot(int qty, Item item, int slotIndex)
    {
        Listener?.StartNewEvent();
        if(Listener != null)
        {
            Listener.TempItem = this[slotIndex].Item;
        }
        
        SetItem(qty, item, slotIndex);

        Listener?.TouchSlot(slotIndex, Listener.TempItem, InventoryListener.SlotTouchMode.Set);
        Display.UpdateItemDisplay(slotIndex);
    }

    public (int qty, Item item) PullItems(int id, int requestedQty, out int unfulfilled)
    {
        unfulfilled = requestedQty;
        Item item = null;

        if(Find(id) is InventoryEntry entry)
        {
            item = entry.Item;

            PullQty(requestedQty, item, out unfulfilled);
            Display.UpdateDisplayAll();
        }
        return (requestedQty - unfulfilled, item);
    }

    public void PushItems(int id, int insertQty, out int remainder, bool isUniqueInstance = false)
    {
        Item item = !isUniqueInstance ? ItemDictionary.items[id] : UnityEngine.Object.Instantiate(ItemDictionary.items[id]);
        
        if(isUniqueInstance) 
        {
            item.CloneKey = item.GetInstanceID().ToString(); 
            UniqueItemManager.Save(item.CloneKey, (PowerUp)item);
        }
        PushQty(insertQty, item, out remainder);
        
        Display.UpdateDisplayAll();
    }

    public abstract void Delete(int slotIndex);
    public abstract void ClearInventory();
    protected abstract void InitializeInventory();
}
