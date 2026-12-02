
using UnityEngine;

public class MobilePlatformSetup : MonoBehaviour
{
    [SerializeField] private GameObject mobilePauseButton;

    [SerializeField] private bool previewMobileUIInEditor;

    private void Awake()
    {
        bool showMobileUI = Application.isMobilePlatform;

#if UNITY_EDITOR
        showMobileUI = previewMobileUIInEditor;
#endif

#if UNITY_ANDROID || UNITY_IOS
        Application.targetFrameRate = 60;
#endif

        if (mobilePauseButton != null)
            mobilePauseButton.SetActive(showMobileUI);
    }
}
