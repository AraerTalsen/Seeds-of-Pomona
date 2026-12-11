using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PowerUpHUD
{
    private int scrollIndex = 0;
    private string sceneName = SceneManager.GetActiveScene().name;
    private GameObject HUDSlot;
    private Transform HUDContainer;
    private PowerUpHelper powerupHelper;
    private PowerUpInvManager invManager;
    private PowerUpHUDManager hudManager;
    public SlotIndexers Indexers { get; private set;}

    public PowerUpInvManager Slots => invManager;

    public bool IsInField => sceneName.CompareTo("Wilderness") == 0 || sceneName.CompareTo("TestArena") == 0;

    public struct SlotIndexers
    {
        public List<GameObject> ActiveHUDSlots { get; private set;}
        public List<int> ActivePUpIndeces { get; private set;}
        public List<int> PassivePUpIndeces { get; private set;}

        public SlotIndexers(List<GameObject> activeHUDSlots, List<int> activePUpIndeces, List<int> passivePUpIndeces)
        {
            ActiveHUDSlots = activeHUDSlots;
            ActivePUpIndeces = activePUpIndeces;
            PassivePUpIndeces = passivePUpIndeces;
        }
    }

    public PowerUpHUD(int capacity, Transform invContainer, FlexInvDisplay.ISlotPrefill prefill, GameObject HUDSlot, Transform HUDContainer, PowerUpHelper helper)
    {
       invManager = new(capacity, invContainer, prefill)
        {
            Controller = this
        };
        hudManager = new(this, invManager);
        this.HUDSlot = HUDSlot;
        this.HUDContainer = HUDContainer;
        powerupHelper = helper;
        Indexers = new(new(), new(), new());
    }

    public void ClearActiveHUD() => Indexers.ActiveHUDSlots.Clear();
    public bool IsSlotLocked(int slotIndex) =>invManager.IsSlotLocked(slotIndex);
    public void ClearInventory() =>invManager.ClearInventory();
    public void TryAddCoolDown(SelectSlot slot, PowerUp powerUp) => powerupHelper.TryAddCoolDown(slot, powerUp);
    public void RebuildSlots(List<InventoryEntry> storedData, List<bool> lockStates) => hudManager.RebuildSlots(storedData, lockStates);
    
    /*public override void SetSlot(int qty, Item item, int slotIndex)
    {
        InventoryEntry prevEntry = this[slotIndex].Clone();
        base.SetSlot(qty, item, slotIndex);

        if(item != null)
        {
            PowerUp t = (PowerUp)item;

            if(prevEntry.IsEmpty && !IsAtCapacity())
            {
                CreateNewEntry();
                if(Listener != null)
                {
                    Listener.InventorySizeDelta++;
                }
                ((FlexInvDisplay)Display).AddNewISlot();
            }
            
            bool isWilderness = sceneName.CompareTo("Wilderness") == 0;
            bool isArena = sceneName.CompareTo("TestArena") == 0;
            if(isWilderness || isArena)
            {
                Display.ToggleLock(slotIndex);
                t.SetExpirationDay(TimerObserver.Instance.CurrentDay + t.Durability);
                AddToolRefToSecondaryList(t, slotIndex);
                powerupHelper.TryAddCoolDown(activeHUDSlots[slotIndex].GetComponent<SelectSlot>(), t);
            }            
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

        bool isWilderness = sceneName.CompareTo("Wilderness") == 0;
        bool isArena = sceneName.CompareTo("TestArena") == 0;
        if(!prevEntry.IsEmpty && (isWilderness || isArena))
        {
            PowerUp t = (PowerUp)prevEntry.Item;
            RemoveToolRefFromSecondaryList(t, slotIndex);
            powerupHelper.TryRemoveCoolDown(slotIndex);
        }

        if(scrollIndex == slotIndex)
        {
            scrollIndex = Mathf.Max(slotIndex - 1, 0);
            UpdateSelectedHUDSlot();
        }
    }*/

    public void TryAddPUp(PowerUp powerUp, int slotIndex)
    {
        if(IsInField)
        {
            invManager.ToggleLock(slotIndex);
            powerUp.SetExpirationDay(TimerObserver.Instance.CurrentDay + powerUp.Durability);
            hudManager.AddToolRefToSecondaryList(powerUp, slotIndex);
            powerupHelper.TryAddCoolDown(Indexers.ActiveHUDSlots[slotIndex].GetComponent<SelectSlot>(), powerUp);
        }
    }

    public void TryRemovePUp(InventoryEntry entry, int slotIndex)
    {
        if(!entry.IsEmpty && IsInField)
        {
            PowerUp powerUp = (PowerUp)entry.Item;
            hudManager.RemoveToolRefFromSecondaryList(powerUp, slotIndex);
            powerupHelper.TryRemoveCoolDown(slotIndex);
        }
    }

    public void CorrectActiveSlotOnDelete(int slotIndex)
    {
        if(scrollIndex >= slotIndex)
        {
            int prevScroll = scrollIndex;
            scrollIndex = Mathf.Max(scrollIndex - 1, 0);
            
            if(prevScroll == slotIndex)
            {
                UpdateSelectedHUDSlot(); 
            }
        }
    }

    /*public void RebuildSlots(List<InventoryEntry> storedData, List<bool> lockStates)
    {
        (storedData, lockStates) = CheckTimerExpirations(storedData, lockStates);
       invManager.LoadFromStorage(storedData);
        
        bool isWilderness = sceneName.CompareTo("Wilderness") == 0;
        bool isArena = sceneName.CompareTo("TestArena") == 0;
        for(int i = 0; i < storedData.Count; i++)
        {
            if((isWilderness || isArena) && !storedData[i].IsEmpty)
            {
                PowerUp tool = (PowerUp)storedData[i].Item;
                if(tool.ExpirationDay == -1)
                {
                    tool.SetExpirationDay(TimerObserver.Instance.CurrentDay + tool.Durability);
                }
                AddToolRefToSecondaryList(tool, i);
                powerupHelper.TryAddCoolDown(activeHUDSlots[i].GetComponent<SelectSlot>(), tool);
                if(!lockStates[i])
                {
                    lockStates[i] = true;
                }
            }
        }
        
        for(int i = 0; i < lockStates.Count; i++)
        {
          invManager.SetSlotLock(i, lockStates[i]);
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
    }*/

    /*public override void LoadFromStorage(List<InventoryEntry> storedData)
    {
        base.LoadFromStorage(storedData);
        
        Display.UpdateItemDisplay(0);
        for(int i = 1; i < Count; i++)
        {
            ((FlexInvDisplay)Display).AddNewISlot();
        }
    }*/

    //public bool IsSlotLocked(int slotIndex) => Display.IsSlotLocked(slotIndex);

    public void PowerupInterface()
    {
        TryPowerupControls();
        UsePowerup();
    }

    private void TryPowerupControls()
    {
        ScrollPowerups();
        KeySelect();
    }

    private void ScrollPowerups()
    {
        int scrollDelta = 0 - (int)Input.mouseScrollDelta.y;
        int pUpCount = Indexers.ActivePUpIndeces.Count;
        int tempIndex = scrollIndex;

        if (pUpCount == 0)
        {
            scrollIndex = 0;
        }
        else if (scrollDelta != 0 && Input.GetKey(KeyCode.LeftShift))
        {
            scrollIndex = (scrollIndex + scrollDelta) % pUpCount;

            if (scrollIndex < 0)
                scrollIndex += pUpCount;
        }

        if(scrollDelta != 0 && Input.GetKey(KeyCode.LeftShift) && pUpCount > 0)
        {
            UpdateSelectedHUDSlot(tempIndex);
        }
    }

    private void KeySelect()
    {
        if(Input.anyKeyDown && Input.GetKey(KeyCode.LeftShift))
        {
            int tempIndex = scrollIndex;
            int count = Indexers.ActiveHUDSlots.Count;

            for(int num = 1; num <= count; num++)
            {
                if(Input.GetKeyDown(num.ToString()))
                {
                    int keyToIndex = num - 1;
                    if(keyToIndex < count)
                    {
                        scrollIndex = keyToIndex;
                        UpdateSelectedHUDSlot(tempIndex);
                    }
                    break;
                }
            }
        }
    }

    private void UpdateSelectedHUDSlot()
    {
        ToggleHUDSlot(scrollIndex);
    }

    private void UpdateSelectedHUDSlot(int prevIndex)
    {
        ToggleHUDSlot(prevIndex);
        ToggleHUDSlot(scrollIndex);
    }

    private void ToggleHUDSlot(int index)
    {
        int count = Indexers.ActiveHUDSlots.Count;
        if(count > 0 && index < count)
        {
            Indexers.ActiveHUDSlots[index].GetComponent<SelectSlot>().ToggleHighlight();
        } 
    }

    private void UsePowerup()
    {
        UseActive();
        UsePassives();
    }

    private void UseActive()
    {
        bool isWilderness = sceneName.CompareTo("Wilderness") == 0;
        bool isArena = sceneName.CompareTo("TestArena") == 0;
        if(Input.GetKeyDown(KeyCode.Q) &&invManager.Count > 1 && (isWilderness || isArena))
        {
            int slotIndex = Indexers.ActivePUpIndeces[scrollIndex];
            powerupHelper.TryUseAbility((PowerUp)invManager[slotIndex].Item, slotIndex);
        }
    }

    private void UsePassives()
    {
        foreach(int i in Indexers.PassivePUpIndeces)
        {
            powerupHelper.TryUseAbility((PowerUp)invManager[i].Item, i);
        }
    }

    
    /*public override void ClearInventory()
    {
        base.ClearInventory();
        Display.SetSlotLock(0, false);
        activeHUDSlots.Clear();
    }

    private void AddToolRefToSecondaryList(PowerUp tool, int slotIndex)
    {
        if(tool.IsActive)
        {
            activePUpIndeces.Add(slotIndex);
            CreateNewHUDSlot(tool.sprite);
        }
        else
        {
            passivePUpIndeces.Add(slotIndex);
        }
    }

    private void RemoveToolRefFromSecondaryList(PowerUp prevTool, int slotIndex)
    {
        if(prevTool.IsActive)
        {
            int index = activePUpIndeces.FindIndex( i => i == slotIndex);
            activePUpIndeces.Remove(slotIndex);
            GameObject g = activeHUDSlots[index];
            activeHUDSlots.RemoveAt(index);
            Object.Destroy(g);
            for(int i = index; i < activePUpIndeces.Count; i++)
            {
                activePUpIndeces[i]--;
            }
        }
        else
        {
            int index = passivePUpIndeces.FindIndex( i => i == slotIndex);
            passivePUpIndeces.Remove(slotIndex);
            for(int i = 0; i < passivePUpIndeces.Count; i++)
            {
                passivePUpIndeces[i]--;
            }
        }
    }*/

    public void CreateNewHUDSlot(Sprite sprite)
    {
        Indexers.ActiveHUDSlots.Add(Object.Instantiate(HUDSlot, HUDContainer));
        UpdateHUDSlotSprite(Indexers.ActiveHUDSlots.Count - 1, sprite);
        if(Indexers.ActiveHUDSlots.Count == 1)
        {
            ToggleHUDSlot(0);
        }
    }

    private void UpdateHUDSlotSprite(int powerupIndex, Sprite sprite)
    {
        Indexers.ActiveHUDSlots[powerupIndex].GetComponent<SelectSlot>().SetSprite(sprite);
    }
}
