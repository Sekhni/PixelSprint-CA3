using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Coins + Upgrade button. Used on Menu and Result (between runs), not during a run:
// a button under the thumb mid-run would be pressed by accident while swiping.
public class WalletHud : MonoBehaviour
{
    [SerializeField] TMP_Text coinsLabel;
    [SerializeField] TMP_Text upgradeLabel;
    [SerializeField] Button upgradeButton;

    Wallet wallet;

    void OnEnable()
    {
        wallet = Wallet.Instance;
        if (wallet == null) return;
        wallet.Changed += Refresh;
        Refresh();
    }

    void OnDisable() { if (wallet != null) wallet.Changed -= Refresh; }

    void Refresh()
    {
        coinsLabel.SetText("Coins {0}", (float)wallet.Coins);                       // no string concat
        upgradeLabel.SetText("Faster lane switch Lv{0} ({1})", (float)(wallet.Level + 1), (float)wallet.NextCost);
        upgradeButton.interactable = wallet.Coins >= wallet.NextCost;
    }

    public void OnUpgradePressed()
    {
        if (wallet != null && wallet.TryUpgrade()) WalletSave.Save(wallet, flush: true);
    }
}
