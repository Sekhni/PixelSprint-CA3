using UnityEngine;

// Week 6 Lab A, Part C. Button lives on the Menu screen only, never during a run.
public class CoinShop : MonoBehaviour
{
    IPurchaseProvider store = new FakePurchaseProvider();
    bool busy;

    public async void OnBuyPack()   // Button handler: async void is acceptable only here
    {
        if (busy || Wallet.Instance == null) return;
        busy = true;
        try
        {
            if (await store.PurchaseAsync("coins_500"))
            {
                Wallet.Instance.Earn(500);
                WalletSave.Save(Wallet.Instance, flush: true);
            }
        }
        finally { busy = false; }
    }
}
