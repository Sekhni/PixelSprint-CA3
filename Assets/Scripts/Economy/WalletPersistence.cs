using UnityEngine;

[DefaultExecutionOrder(-40)]
[RequireComponent(typeof(Wallet))]
public class WalletPersistence : MonoBehaviour
{
    Wallet wallet;

    void Awake()
    {
        wallet = GetComponent<Wallet>();
        WalletSave.Load(wallet);
        wallet.Changed += () => WalletSave.Save(wallet);
    }

    // OnApplicationQuit is not reliable on Android; pause is.
    void OnApplicationPause(bool paused) { if (paused) WalletSave.Save(wallet, flush: true); }
}
