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

    public IEnumerator FadeOut() => Fade(0f, 1f);
    public IEnumerator FadeIn()  => Fade(1f, 0f);

    IEnumerator Fade(float from, float to) {
        group.blocksRaycasts = true;            // no clicking during the fade
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime) {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;                  // wait one frame
        }
        group.alpha = to;
        group.blocksRaycasts = to > 0f;
    }
}
