using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Feedback loop on the core verb (Week 5): sound on lane change, coin pop on dodge,
// red flash + shake + haptic on crash. Timed effects use Awaitable, not coroutines.
public class FeedbackFx : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip laneClip, jumpClip, slideClip, coinClip, crashClip, winClip;
    [SerializeField] Image flash;
    [SerializeField] TMP_Text coinPopup;
    [SerializeField] CameraFollow cameraFollow;

    CancellationTokenSource flashCts, popCts;

    void OnDestroy()
    {
        flashCts?.Cancel(); flashCts?.Dispose();
        popCts?.Cancel(); popCts?.Dispose();
    }

    public void Lane() => Play(laneClip, 0.6f);
    public void Jump() => Play(jumpClip, 0.7f);
    public void Slide() => Play(slideClip, 0.7f);

    public void Coins(int amount)
    {
        Play(coinClip, 0.5f);
        if (!coinPopup) return;
        coinPopup.SetText("+{0}", (float)amount);
        Restart(ref popCts);
        _ = PopAsync(popCts.Token);
    }

    public void Crash()
    {
        Play(crashClip, 1f);
        Haptics.Pulse();
        if (cameraFollow) cameraFollow.Shake(0.25f, 0.3f);
        Restart(ref flashCts);
        _ = FlashAsync(new Color(0.9f, 0.15f, 0.2f, 0.55f), 0.45f, flashCts.Token);
    }

    public void Win()
    {
        Play(winClip, 1f);
        Restart(ref flashCts);
        _ = FlashAsync(new Color(1f, 0.9f, 0.3f, 0.35f), 0.6f, flashCts.Token);
    }

    void Play(AudioClip clip, float volume)
    {
        if (source && clip) source.PlayOneShot(clip, volume);
    }

    void Restart(ref CancellationTokenSource cts)
    {
        cts?.Cancel(); cts?.Dispose();
        cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
    }

    async Awaitable FlashAsync(Color c, float duration, CancellationToken ct)
    {
        if (!flash) return;
        try
        {
            flash.enabled = true;
            float a0 = c.a;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                c.a = Mathf.Lerp(a0, 0f, t / duration);
                flash.color = c;
                await Awaitable.NextFrameAsync(ct);
            }
        }
        catch (OperationCanceledException) { }
        finally { if (flash) flash.enabled = false; }
    }

    async Awaitable PopAsync(CancellationToken ct)
    {
        try
        {
            var rt = coinPopup.rectTransform;
            coinPopup.enabled = true;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                float s = 1f + 0.4f * Mathf.Sin(Mathf.Clamp01(t / 0.5f) * Mathf.PI);
                rt.localScale = new Vector3(s, s, 1f);
                await Awaitable.NextFrameAsync(ct);
            }
        }
        catch (OperationCanceledException) { }
        finally { if (coinPopup) coinPopup.enabled = false; }
    }
}
