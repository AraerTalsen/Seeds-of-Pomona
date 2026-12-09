using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpHUDManager
{
    private PowerUpDisplay _display;
    private PowerUpInvManager _manager;

    public PowerUpHUDManager(PowerUpDisplay display, PowerUpInvManager manager)
    {
        _display = display;
        _manager = manager;
    }

    public void RebuildSlots(List<InventoryEntry> storedData, List<bool> lockStates)
    {
        (storedData, lockStates) = CheckTimerExpirations(storedData, lockStates);
       _manager.LoadFromStorage(storedData);
        
        for(int i = 0; i < storedData.Count; i++)
        {
            if(_display.IsInField && !storedData[i].IsEmpty)
            {
                PowerUp tool = (PowerUp)storedData[i].Item;
                if(tool.ExpirationDay == -1)
                {
                    tool.SetExpirationDay(TimerObserver.Instance.CurrentDay + tool.Durability);
                }
                AddToolRefToSecondaryList(tool, i);
                powerupHelper.TryAddCoolDown(_display.Indexers.ActiveHUDSlots[i].GetComponent<SelectSlot>(), tool);
                if(!lockStates[i])
                {
                    lockStates[i] = true;
                }
            }
        }
        
        for(int i = 0; i < lockStates.Count; i++)
        {
          _manager.SetSlotLock(i, lockStates[i]);
        }
    }

    private (List<InventoryEntry>, List<bool>) CheckTimerExpirations(List<InventoryEntry> entries, List<bool> lockStates)
    {
        for(int i = entries.Count - 1; i >= 0 ; i--)
        {
            if(!entries[i].IsEmpty && ((PowerUp)entries[i].Item).IsExpired)
            {
                if(i != entries.Count - 1)
                {
                    entries.RemoveAt(i);
                    lockStates.RemoveAt(i);

                    if(!entries[^1].IsEmpty)
                    {
                        entries.Add(InventoryEntry.Empty());
                        lockStates.Add(false);
                    }
                }
                else
                {
                    entries[i].Remove();
                    lockStates[i] = false;
                }
            }
        }

        return (entries, lockStates);
    }

    private void AddToolRefToSecondaryList(PowerUp tool, int slotIndex)
    {
        if(tool.IsActive)
        {
            _display.Indexers.ActivePUpIndeces.Add(slotIndex);
            _display.CreateNewHUDSlot(tool.sprite);
        }
        else
        {
            _display.Indexers.PassivePUpIndeces.Add(slotIndex);
        }
    }

    private void RemoveToolRefFromSecondaryList(PowerUp prevTool, int slotIndex)
    {
        if(prevTool.IsActive)
        {
            int index = _display.Indexers.ActivePUpIndeces.FindIndex( i => i == slotIndex);
            _display.Indexers.ActivePUpIndeces.Remove(slotIndex);
            GameObject g = _display.Indexers.ActiveHUDSlots[index];
            _display.Indexers.ActiveHUDSlots.RemoveAt(index);
            Object.Destroy(g);
            for(int i = index; i < _display.Indexers.ActivePUpIndeces.Count; i++)
            {
                _display.Indexers.ActivePUpIndeces[i]--;
            }
        }
        else
        {
            int index = _display.Indexers.PassivePUpIndeces.FindIndex( i => i == slotIndex);
            _display.Indexers.PassivePUpIndeces.Remove(slotIndex);
            for(int i = 0; i < _display.Indexers.PassivePUpIndeces.Count; i++)
            {
                _display.Indexers.PassivePUpIndeces[i]--;
            }
        }
    }
}
