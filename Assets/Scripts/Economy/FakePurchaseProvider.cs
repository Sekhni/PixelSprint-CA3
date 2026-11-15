using UnityEngine;

// Week 6 Lab A, Part C. No store SDK this semester; nothing leaves the device.
public class FakePurchaseProvider : IPurchaseProvider
{
    public async Awaitable<bool> PurchaseAsync(string productId)
    {
        Debug.Log($"[iap-stub] purchase {productId}");
        Telemetry.Log("purchase_stub", ("product_id", productId));
        await Awaitable.WaitForSecondsAsync(0.5f);   // fake store dialog
        return true;                                  // real SDK result goes here later
    }
}
