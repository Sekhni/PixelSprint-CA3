using UnityEngine;

// Week 6 Lab A. Gameplay depends on this interface, never on a store SDK.
public interface IPurchaseProvider
{
    Awaitable<bool> PurchaseAsync(string productId);
}
