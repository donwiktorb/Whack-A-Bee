
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect lastSafeArea;
    private Vector2Int lastResolution;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        Rect safeArea = Screen.safeArea;

        Vector2Int resolution = new Vector2Int(
            Screen.width,
            Screen.height
        );

        if (safeArea != lastSafeArea ||
            resolution != lastResolution)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        Rect safe = Screen.safeArea;

        Vector2 anchorMin = new Vector2(
            safe.xMin / Screen.width,
            safe.yMin / Screen.height
        );

        Vector2 anchorMax = new Vector2(
            safe.xMax / Screen.width,
            safe.yMax / Screen.height
        );

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        lastSafeArea = safe;

        lastResolution = new Vector2Int(
            Screen.width,
            Screen.height
        );
    }
}
