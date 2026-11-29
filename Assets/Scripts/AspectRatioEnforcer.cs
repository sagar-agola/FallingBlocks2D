using UnityEngine;

/// <summary>
/// THIS ONE FILE IS AI GENERATED
/// Keeps the game at a fixed aspect ratio (3:5) in a resizable window.
///  1. When the player finishes resizing the window, it is snapped back to 3:5.
///  2. While the window is not 3:5 (mid-drag, fullscreen, maximised), the main
///     camera is letterboxed/pillarboxed so the game view itself never stretches.
/// Spawns itself automatically at startup; no scene setup needed.
/// </summary>
public class AspectRatioEnforcer : MonoBehaviour
{
    const float TargetAspect = 3f / 5f;   // width / height
    const float SettleDelay = 0.2f;       // seconds the size must be stable before snapping
    const int MinHeight = 300;

    int lastWidth, lastHeight;
    int prevSettledWidth, prevSettledHeight;
    float changedAt = -1f;
    Camera mainCam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        var go = new GameObject("AspectRatioEnforcer");
        DontDestroyOnLoad(go);
        go.AddComponent<AspectRatioEnforcer>();
    }

    void Start()
    {
        CreateBackgroundCamera();
        lastWidth = prevSettledWidth = Screen.width;
        lastHeight = prevSettledHeight = Screen.height;
        ApplyLetterbox();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            changedAt = Time.unscaledTime;
            ApplyLetterbox();
        }

#if !UNITY_EDITOR
        if (changedAt >= 0f && Time.unscaledTime - changedAt > SettleDelay)
        {
            changedAt = -1f;
            SnapWindow();
        }
#endif

        // Scene reloads (e.g. restart after game over) bring a new camera.
        if (mainCam == null) ApplyLetterbox();
    }

    void SnapWindow()
    {
        if (Screen.fullScreenMode != FullScreenMode.Windowed) return;

        int w = Screen.width, h = Screen.height;
        if (Mathf.Abs((float)w / h - TargetAspect) < 0.01f)
        {
            prevSettledWidth = w; prevSettledHeight = h;
            return;
        }

        // Follow whichever edge the player dragged more.
        float dw = Mathf.Abs(w - prevSettledWidth) / (float)prevSettledWidth;
        float dh = Mathf.Abs(h - prevSettledHeight) / (float)prevSettledHeight;
        int newW, newH;
        if (dw > dh) { newW = w; newH = Mathf.RoundToInt(w / TargetAspect); }
        else         { newH = h; newW = Mathf.RoundToInt(h * TargetAspect); }

        // Keep it on screen and not absurdly small.
        int maxH = Mathf.RoundToInt(Screen.currentResolution.height * 0.9f);
        newH = Mathf.Clamp(newH, MinHeight, Mathf.Max(MinHeight, maxH));
        newW = Mathf.RoundToInt(newH * TargetAspect);

        prevSettledWidth = newW; prevSettledHeight = newH;
        Screen.SetResolution(newW, newH, FullScreenMode.Windowed);
    }

    void ApplyLetterbox()
    {
        mainCam = Camera.main;
        if (mainCam == null) return;

        float windowAspect = (float)Screen.width / Screen.height;
        float scale = windowAspect / TargetAspect;

        if (scale > 1f) // window too wide -> bars left/right
        {
            float w = 1f / scale;
            mainCam.rect = new Rect((1f - w) / 2f, 0f, w, 1f);
        }
        else            // window too tall -> bars top/bottom
        {
            mainCam.rect = new Rect(0f, (1f - scale) / 2f, 1f, scale);
        }
    }

    // Clears the whole window to black so the bars don't show garbage.
    void CreateBackgroundCamera()
    {
        var go = new GameObject("LetterboxBackgroundCamera");
        go.transform.SetParent(transform);
        var cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.cullingMask = 0;
        cam.depth = -100;
        cam.orthographic = true;
    }
}
