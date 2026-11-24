using System;

public class ShopProperties
{
    private Action<string, string, string> onComplete;

    public Action<string, string, string> OnComplete => onComplete;
    public PlayerInventory Inventory { get; set; }

    public ShopProperties(Action<string, string, string> action) => onComplete = action;
}
