using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : FlexDDI
{
    public Action<PowerUp, int> TryAddPUpToDisplay { get; set; }
    public Action<InventoryEntry, int> TryRemovePUpFromDisplay { get; set; }
    
    public PowerUpManager(int capacity, Transform invContainer, FlexInvDisplay.ISlotPrefill prefill, bool hasListener = false) :
    base(capacity, invContainer, prefill, hasListener) {}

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
            
            TryAddPUpToDisplay((PowerUp)item, slotIndex);           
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

        TryRemovePUpFromDisplay(prevEntry, slotIndex);

        //Start here - find integration between this and PowerUpDisplay for this block
        /*if(scrollIndex == slotIndex)
        {
            scrollIndex = Mathf.Max(slotIndex - 1, 0);
            UpdateSelectedHUDSlot();
        }*/
    }
}
