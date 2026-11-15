using UnityEngine;

// Week 6 Lab A. On the persistent App object. Level = lane-switch speed upgrade.
public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    public int Coins { get; private set; }
    public int Level { get; private set; }
    public event System.Action Changed;
    public int NextCost => (int)(100 * Mathf.Pow(1.5f, Level));

    void Awake() => Instance = this;

    public void Earn(int n) { Coins += n; Changed?.Invoke(); }

    public void Restore(int c, int l) { Coins = c; Level = l; Changed?.Invoke(); }

    public bool TryUpgrade()
    {
        int cost = NextCost;                 // capture before Level++ (Week 6 Lab B tip)
        if (Coins < cost) return false;
        Coins -= cost; Level++;
        Telemetry.Log("upgrade_purchased", ("upgrade_id", "lane_speed"),
            ("level", Level), ("cost", cost), ("coins_left", Coins));
        Changed?.Invoke();
        return true;
    }
}
