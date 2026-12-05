using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Feedback loop on the core verb (Week 5): sound on lane change, coin pop on dodge,
// red flash + shake + haptic on crash.
// CA3 performance fix: the coin pop and the flash used to be async Awaitables that awaited
// NextFrameAsync(token) every frame. On the S22 Development Build that cost 29-52 bytes of
// garbage per frame during a run (one new token registration per frame per effect, and a
// new linked CancellationTokenSource per dodge). They are now plain timers in Update,
// which allocate nothing.
public class FeedbackFx : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip laneClip, jumpClip, slideClip, coinClip, crashClip, winClip;
    [SerializeField] Image flash;
    [SerializeField] TMP_Text coinPopup;
    [SerializeField] CameraFollow cameraFollow;

    const float PopTime = 0.5f;
    float popT = -1f;                    // < 0 means the effect is not running
    float flashT = -1f, flashTime;
    Color flashColor;

    public void Lane() => Play(laneClip, 0.6f);
    public void Jump() => Play(jumpClip, 0.7f);
    public void Slide() => Play(slideClip, 0.7f);

    public void Coins(int amount)
    {
        Play(coinClip, 0.5f);
        if (!coinPopup) return;
        coinPopup.SetText("+{0}", (float)amount);
        coinPopup.enabled = true;
        popT = 0f;                       // restart the pop
    }

    public void Crash()
    {
        Play(crashClip, 1f);
        Haptics.Pulse();
        if (cameraFollow) cameraFollow.Shake(0.25f, 0.3f);
        StartFlash(new Color(0.9f, 0.15f, 0.2f, 0.55f), 0.45f);
    }

    public void Win()
    {
        Play(winClip, 1f);
        StartFlash(new Color(1f, 0.9f, 0.3f, 0.35f), 0.6f);
    }

    void StartFlash(Color c, float duration)
    {
        if (!flash) return;
        flashColor = c; flashTime = duration; flashT = 0f;
        flash.enabled = true;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (popT >= 0f)
        {
            popT += dt;
            float s = 1f + 0.4f * Mathf.Sin(Mathf.Clamp01(popT / PopTime) * Mathf.PI);
            coinPopup.rectTransform.localScale = new Vector3(s, s, 1f);
            if (popT >= PopTime) { popT = -1f; coinPopup.enabled = false; }
        }

        if (flashT >= 0f)
        {
            flashT += dt;
            var c = flashColor;
            c.a = Mathf.Lerp(flashColor.a, 0f, flashT / flashTime);
            flash.color = c;
            if (flashT >= flashTime) { flashT = -1f; flash.enabled = false; }
        }
    }

    void Play(AudioClip clip, float volume)
    {
        if (source && clip) source.PlayOneShot(clip, volume);
    }
}
