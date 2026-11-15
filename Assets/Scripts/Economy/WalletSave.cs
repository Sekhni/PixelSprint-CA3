using UnityEngine;

// Week 6 Lab A, Part D.
// flush=false writes PlayerPrefs in memory only (cheap, called on every coin);
// flush=true writes to disk. Disk flushes happen on pause, upgrade and
// end of run, so a dodge does not trigger a disk write every second mid-run.
public static class WalletSave
{
    const string CoinsKey = "wallet.coins", LevelKey = "wallet.level";

    public static void Save(Wallet w, bool flush = false)
    {
        PlayerPrefs.SetInt(CoinsKey, w.Coins);
        PlayerPrefs.SetInt(LevelKey, w.Level);
        if (flush) PlayerPrefs.Save();
    }

    public static void Load(Wallet w) =>
        w.Restore(PlayerPrefs.GetInt(CoinsKey, 0), PlayerPrefs.GetInt(LevelKey, 0));
}
