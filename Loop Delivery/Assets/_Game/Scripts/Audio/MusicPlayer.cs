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

        if (activeSource.clip == clip && activeSource.isPlaying)
        {
            // Keep playing seamlessly from current timestamp; smoothly restore volume if ducked.
            StartTransition(FadeVolumeRoutine(targetVolume, Mathf.Max(0.25f, transitionSeconds * 0.6f)));
            return;
        }

        if (!activeSource.isPlaying)
        {
            activeSource.clip = clip;
            activeSource.volume = 0f;
            activeSource.Play();
            StartTransition(FadeVolumeRoutine(targetVolume, Mathf.Max(0.2f, transitionSeconds * 0.5f)));
            return;
        }

        StartTransition(CrossfadeRoutine(clip, targetVolume, Mathf.Max(0.2f, transitionSeconds)));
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
            activeSource.volume = targetVolume;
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

        float startVolume = activeSource.volume;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            activeSource.volume = Mathf.Lerp(startVolume, destinationVolume, t / duration);
            yield return null;
        }
        activeSource.volume = destinationVolume;
        transitionCoroutine = null;
    }

    private IEnumerator CrossfadeRoutine(AudioClip nextClip, float nextVolume, float duration)
    {
        incomingSource.clip = nextClip;
        incomingSource.volume = 0f;
        incomingSource.Play();

        float startVol = activeSource.volume;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.Clamp01(t / duration);
            activeSource.volume = Mathf.Lerp(startVol, 0f, p);
            incomingSource.volume = Mathf.Lerp(0f, nextVolume, p);
            yield return null;
        }

        activeSource.volume = 0f;
        activeSource.Stop();
        incomingSource.volume = nextVolume;

        (activeSource, incomingSource) = (incomingSource, activeSource);
        transitionCoroutine = null;
    }
}
