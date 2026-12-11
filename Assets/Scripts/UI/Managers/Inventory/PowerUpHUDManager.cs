using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpHUDManager
{
    private PowerUpHUD _controller;
    private PowerUpInvManager _manager;

    public PowerUpHUDManager(PowerUpHUD controller, PowerUpInvManager manager)
    {
        _controller = controller;
        _manager = manager;
    }

    public void RebuildSlots(List<InventoryEntry> storedData, List<bool> lockStates)
    {
        (storedData, lockStates) = CheckTimerExpirations(storedData, lockStates);
       _manager.LoadFromStorage(storedData);
        
        for(int i = 0; i < storedData.Count; i++)
        {
            if(_controller.IsInField && !storedData[i].IsEmpty)
            {
                PowerUp tool = (PowerUp)storedData[i].Item;
                if(tool.ExpirationDay == -1)
                {
                    tool.SetExpirationDay(TimerObserver.Instance.CurrentDay + tool.Durability);
                }
                AddToolRefToSecondaryList(tool, i);
                _controller.TryAddCoolDown(_controller.Indexers.ActiveHUDSlots[i].GetComponent<SelectSlot>(), tool);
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

    public void AddToolRefToSecondaryList(PowerUp tool, int slotIndex)
    {
        if(tool.IsActive)
        {
            _controller.Indexers.ActivePUpIndeces.Add(slotIndex);
            _controller.CreateNewHUDSlot(tool.sprite);
        }
        else
        {
            _controller.Indexers.PassivePUpIndeces.Add(slotIndex);
        }
    }

    public void RemoveToolRefFromSecondaryList(PowerUp prevTool, int slotIndex)
    {
        if(prevTool.IsActive)
        {
            int index = _controller.Indexers.ActivePUpIndeces.FindIndex( i => i == slotIndex);
            _controller.Indexers.ActivePUpIndeces.Remove(slotIndex);
            GameObject g = _controller.Indexers.ActiveHUDSlots[index];
            _controller.Indexers.ActiveHUDSlots.RemoveAt(index);
            Object.Destroy(g);
            for(int i = index; i < _controller.Indexers.ActivePUpIndeces.Count; i++)
            {
                _controller.Indexers.ActivePUpIndeces[i]--;
            }
        }
        else
        {
            int index = _controller.Indexers.PassivePUpIndeces.FindIndex( i => i == slotIndex);
            _controller.Indexers.PassivePUpIndeces.Remove(slotIndex);
            for(int i = 0; i < _controller.Indexers.PassivePUpIndeces.Count; i++)
            {
                _controller.Indexers.PassivePUpIndeces[i]--;
            }
        }
    }
}
