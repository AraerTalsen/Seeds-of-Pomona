using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpInvManager : FlexDDI
{
    public PowerUpDisplay PUpDisplay { get; set; }
    
    public PowerUpInvManager(int capacity, Transform invContainer, FlexInvDisplay.ISlotPrefill prefill, bool hasListener = false) :
    base(capacity, invContainer, prefill, hasListener) {}
    
    public bool IsSlotLocked(int slotIndex) => Display.IsSlotLocked(slotIndex);
    public void ToggleLock(int slotIndex) => Display.ToggleLock(slotIndex);
    public void SetSlotLock(int slotIndex, bool isLocked) => Display.SetSlotLock(slotIndex, isLocked);
    
    public override void SetSlot(int qty, Item item, int slotIndex)
    {
        InventoryEntry prevEntry = this[slotIndex].Clone();
        base.SetSlot(qty, item, slotIndex);

        if(item != null)
        {
            if(prevEntry.IsEmpty && !IsAtCapacity())
            {
                CreateNewEntry();
                if(Listener != null)
                {
                    Listener.InventorySizeDelta++;
                }
                ((FlexInvDisplay)Display).AddNewISlot();
            }
            
            PUpDisplay.TryAddPUpToDisplay((PowerUp)item, slotIndex);           
        }
        else
        {
            Delete(slotIndex);
        }
    }

    public override void Delete(int slotIndex)
    {
        InventoryEntry prevEntry = this[slotIndex].Clone();

        if(slotIndex != Count - 1)
        {
            base.Delete(slotIndex);
            ((FlexInvDisplay)Display).RemoveSlotAt(slotIndex);

            if(!this[Count - 1].IsEmpty)
            {
                CreateNewEntry();
                if(Listener != null)
                {
                    Listener.InventorySizeDelta++;
                }
                ((FlexInvDisplay)Display).AddNewISlot();
            }
        }
        else
        {
            Listener?.StartNewEvent();
            if(Listener != null)
            {
                Listener.TempItem = this[slotIndex].Item;
            }
            
            this[slotIndex].Remove();
            Listener?.TouchSlot(slotIndex, Listener.TempItem, InventoryListener.SlotTouchMode.Cleared);
            Display.UpdateItemDisplay(slotIndex);

            if(Display.IsSlotLocked(slotIndex))
            {
                Display.ToggleLock(slotIndex);
            }
        }

        PUpDisplay.TryRemovePUpFromDisplay(prevEntry, slotIndex);

        PUpDisplay.CorrectActiveSlotOnDelete(slotIndex);
    }

    public override void ClearInventory()
    {
        base.ClearInventory();
        Display.SetSlotLock(0, false);
        PUpDisplay.ClearActiveHUD();
    }

    public override void LoadFromStorage(List<InventoryEntry> storedData)
    {
        base.LoadFromStorage(storedData);
        
        Display.UpdateItemDisplay(0);
        for(int i = 1; i < Count; i++)
        {
            ((FlexInvDisplay)Display).AddNewISlot();
        }
    }
}
