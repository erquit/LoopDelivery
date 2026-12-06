using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour {
    [SerializeField] CanvasGroup group;
    [SerializeField] float duration = 0.5f;

    public static ScreenFader Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Destroy the duplicate
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public IEnumerator FadeOut() => Fade(0f, 1f, duration);
    public IEnumerator FadeIn()  => Fade(1f, 0f, duration);
    public IEnumerator FadeOut(float customDuration) => Fade(0f, 1f, customDuration);
    public IEnumerator FadeIn(float customDuration)  => Fade(1f, 0f, customDuration);

    IEnumerator Fade(float from, float to, float fadeDuration) {
        if (group == null) yield break;
        group.blocksRaycasts = true;            // no clicking during the fade
        if (fadeDuration > 0f)
        {
            for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime) {
                group.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;                  // wait one frame
            }
        }
        group.alpha = to;
        group.blocksRaycasts = to > 0f;
    }
}
