using UnityEngine;

// Week 2 Lab A, Part E. Every HUD element lives under this panel.
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    RectTransform _rt;
    Rect _applied;
    Vector2Int _screen;

    void Awake() { _rt = GetComponent<RectTransform>(); Apply(); }

    void Update()
    {
        if (Screen.safeArea != _applied || _screen.x != Screen.width || _screen.y != Screen.height)
            Apply();
    }

    void Apply()
    {
        _applied = Screen.safeArea;
        _screen = new Vector2Int(Screen.width, Screen.height);
        if (Screen.width <= 0 || Screen.height <= 0) return;
        Vector2 min = _applied.position;
        Vector2 max = _applied.position + _applied.size;
        min.x /= Screen.width; min.y /= Screen.height;
        max.x /= Screen.width; max.y /= Screen.height;
        _rt.anchorMin = min; _rt.anchorMax = max;
        _rt.offsetMin = Vector2.zero; _rt.offsetMax = Vector2.zero;
    }
}
