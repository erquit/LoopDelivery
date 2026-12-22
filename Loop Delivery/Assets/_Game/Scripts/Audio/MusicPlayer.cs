using System.Collections;
using UnityEngine;

// Persistent background music player shared seamlessly across TitleScreen and Main scenes.
// Keeps the same track playing across scene loads (with smooth ducking during transitions)
// and performs true overlapping crossfades when switching between Day and Night tracks.
public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance { get; private set; }

    private AudioSource activeSource;
    private AudioSource incomingSource;
    private Coroutine transitionCoroutine;
    private float targetVolume = 0.2f;
    private float activeLevel;
    private float incomingLevel;

    // Route ambience can move out of the way of a receipt without cancelling a crossfade.
    // The title and legacy scenes use unity gain.
    public float SceneGain { get; set; } = 1f;

    private void LateUpdate()
    {
        if (activeSource == null || incomingSource == null) return;
        float gain = Mathf.Clamp01(SceneGain);
        activeSource.volume = activeLevel * gain;
        incomingSource.volume = incomingLevel * gain;
    }

    public AudioClip CurrentClip => activeSource != null ? activeSource.clip : null;

    public static MusicPlayer EnsureInstance()
    {
        if (Instance != null) return Instance;
        var go = new GameObject("PersistentMusicPlayer");
        return go.AddComponent<MusicPlayer>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        activeSource = CreateSource("MusicSource_A");
        incomingSource = CreateSource("MusicSource_B");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private AudioSource CreateSource(string childName)
    {
        var child = new GameObject(childName);
        child.transform.SetParent(transform, false);
        var src = child.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = true;
        src.spatialBlend = 0f;
        src.volume = 0f;
        return src;
    }

    public void PlayOrKeep(AudioClip clip, float volume, float transitionSeconds = 1.2f)
    {
        if (clip == null) return;
        targetVolume = Mathf.Clamp01(volume);

        if (incomingSource.clip == clip && incomingSource.isPlaying)
        {
            // Moving indoors while a district is still fading in should not restart its music.
            return;
        }

        if (activeSource.clip == clip && activeSource.isPlaying)
        {
            // Keep playing seamlessly from current timestamp; smoothly restore volume if ducked.
            StartTransition(FadeVolumeRoutine(targetVolume, Mathf.Max(0.25f, transitionSeconds * 0.6f)));
            return;
        }

        if (!activeSource.isPlaying)
        {
            activeSource.clip = clip;
            activeLevel = 0f;
            activeSource.volume = 0f;
            activeSource.Play();
            StartTransition(FadeVolumeRoutine(targetVolume, Mathf.Max(0.2f, transitionSeconds * 0.5f)));
            return;
        }

        StartTransition(CrossfadeRoutine(clip, Mathf.Max(0.2f, transitionSeconds)));
    }

    public void DuckVolume(float volumeFactor, float duration)
    {
        if (activeSource == null || !activeSource.isPlaying) return;
        float ducked = targetVolume * Mathf.Clamp01(volumeFactor);
        StartTransition(FadeVolumeRoutine(ducked, Mathf.Max(0.05f, duration)));
    }

    public void UpdateLiveVolume(float volume)
    {
        targetVolume = Mathf.Clamp01(volume);
        if (transitionCoroutine == null && activeSource != null && activeSource.isPlaying)
            activeLevel = targetVolume;
    }

    private void StartTransition(IEnumerator routine)
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(routine);
    }

    private IEnumerator FadeVolumeRoutine(float destinationVolume, float duration)
    {
        if (incomingSource.isPlaying)
            incomingSource.Stop();

        incomingLevel = 0f;
        float startVolume = activeLevel;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            activeLevel = Mathf.Lerp(startVolume, destinationVolume, t / duration);
            yield return null;
        }
        activeLevel = destinationVolume;
        transitionCoroutine = null;
    }

    private IEnumerator CrossfadeRoutine(AudioClip nextClip, float duration)
    {
        incomingLevel = 0f;
        incomingSource.clip = nextClip;
        incomingSource.volume = 0f;
        incomingSource.Play();

        float startVol = activeLevel;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.Clamp01(t / duration);
            activeLevel = Mathf.Lerp(startVol, 0f, p);
            incomingLevel = Mathf.Lerp(0f, targetVolume, p);
            yield return null;
        }

        activeSource.volume = 0f;
        activeSource.Stop();
        activeLevel = targetVolume;
        incomingLevel = 0f;

        (activeSource, incomingSource) = (incomingSource, activeSource);
        transitionCoroutine = null;
    }
}
