using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class M_SoundResource : MonoBehaviour
{
    [SerializeField] private ESOF_Scene sceneEventSO;
    public ESOF_Scene SceneEventSO => sceneEventSO;
    [SerializeField] private DSOF_SoundResource soundResourceDSOF;
    public DSOF_SoundResource SoundResourceDSOF => soundResourceDSOF;
    [SerializeField] private AudioClip currentBGM;
    [SerializeField] private AudioSource audioSource;
    [Header("Fade Settings")]
    [SerializeField] private float fadeOutThreshold = 5f; // seconds before clip end to start fading
    [SerializeField] private float fadeOutDuration = 3f; // how long the fade lasts
    [SerializeField] private AnimationCurve fadeOutCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    [SerializeField] private bool stopOnFadeComplete = false;
    private Coroutine fadeCoroutine;
    private bool isFading = false;
    [Header("Timeline")]
    [Range(0f, 1f)]
    [SerializeField] private float timelineNormalized = 0f; // 0..1 slider in inspector
    private float lastAppliedTimeline = -1f; // used to avoid repeated seeks
    [Header("Auto Restart")]
    [SerializeField] private bool autoRestartEnabled = false;
    [SerializeField] private float autoRestartDelay = 2f; // seconds to wait before restarting the same clip
    private Coroutine restartCoroutine;
    [Header("Master Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 1f;
    public float MasterVolume => masterVolume;


    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        if (sceneEventSO != null)
        {
            sceneEventSO.SceneDataResponseSendEvent += OnSceneDataResponseReceived;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (sceneEventSO != null)
        {
            sceneEventSO.SceneDataResponseSendEvent -= OnSceneDataResponseReceived;
        }
    }

    private void Start()
    {
        // Ensure we request scene data when entering Play Mode even
        // if the sceneLoaded event doesn't fire for the already-active scene.
        RequestCurrentSceneData();
    }

    private void OnValidate()
    {
        masterVolume = Mathf.Clamp01(masterVolume);
        if (audioSource != null && !isFading && !Mathf.Approximately(audioSource.volume, masterVolume))
            audioSource.volume = masterVolume;
        // Sync loop state in editor when toggling auto-restart
        if (audioSource != null)
            audioSource.loop = !autoRestartEnabled;
        // Apply inspector timeline changes while editing
        if (audioSource != null && audioSource.clip != null)
        {
            float clamped = Mathf.Clamp01(timelineNormalized);
            if (!Mathf.Approximately(clamped, lastAppliedTimeline))
            {
                lastAppliedTimeline = clamped;
                audioSource.time = clamped * audioSource.clip.length;
                if (!audioSource.isPlaying)
                    audioSource.Play();
            }
        }
    }

    private void Update()
    {
        if (audioSource == null)
            return;

        UpdateVolume();
        CheckAndStartFade();
        UpdateTimeline();
    }

    // Keep volume in sync with masterVolume when no fade is active
    private void UpdateVolume()
    {
        if (!isFading && !Mathf.Approximately(audioSource.volume, masterVolume))
            audioSource.volume = masterVolume;
    }

    // Check the clip remaining time and schedule a fade if needed
    private void CheckAndStartFade()
    {
        if (!isFading && audioSource.clip != null && audioSource.isPlaying)
        {
            float remaining = audioSource.clip.length - audioSource.time;
            if (remaining <= fadeOutThreshold)
                StartFadeOut(remaining);
        }
    }

    // Update the timeline slider: seek when the inspector slider changed,
    // otherwise reflect the current playback time back into the slider.
    private void UpdateTimeline()
    {
        if (audioSource.clip == null)
            return;

        float clipLen = Mathf.Max(0.0001f, audioSource.clip.length);
        float currentNormalizedFromAudio = audioSource.time / clipLen;
        float clamped = Mathf.Clamp01(timelineNormalized);

        // If slider was changed since last applied, apply it (seek)
        if (!Mathf.Approximately(clamped, lastAppliedTimeline))
        {
            lastAppliedTimeline = clamped;
            float seekTime = clamped * audioSource.clip.length;
            audioSource.time = seekTime;
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            // Otherwise, update the slider to reflect current playback position
            if (!Mathf.Approximately(currentNormalizedFromAudio, timelineNormalized))
            {
                timelineNormalized = currentNormalizedFromAudio;
                lastAppliedTimeline = timelineNormalized;
            }
        }
    }

    // Called by SceneManager when a scene finishes loading.
    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RequestCurrentSceneData();
    }

    // Separate method that requests scene data for the current active scene.
    public void RequestCurrentSceneData()
    {
        //Debug.Log(SceneManager.GetActiveScene().name);
        sceneEventSO?.SceneDataRequestEvent?.Invoke(SceneManager.GetActiveScene().name);
    }

    // Handler for responses containing SceneData
    private void OnSceneDataResponseReceived(SceneData data)
    {
        //Debug.Log(data.sceneType);
        if (data.sceneType == SceneType.InGame)
        {
            if (soundResourceDSOF == null)
                return;

            var list = soundResourceDSOF.BattleBGMList;
            if (list == null || list.Count == 0)
                return;

            int idx = UnityEngine.Random.Range(0, list.Count);
            var sr = list[idx];
            if (sr.audioClip == null)
                return;

            currentBGM = sr.audioClip;

            AudioSource src = audioSource ?? GetComponent<AudioSource>();
            if (src == null)
            {
                src = gameObject.AddComponent<AudioSource>();
                audioSource = src;
            }

            src.clip = currentBGM;
            src.volume = masterVolume;
            // If auto-restart is enabled we want the coroutine to handle restarting
            // (so we must NOT set the AudioSource to loop). When auto-restart is
            // disabled, default to looping behavior for continuous BGM.
            src.loop = !autoRestartEnabled;
            src.Play();
            // Ensure fade monitoring begins for the new clip
            isFading = false;
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }
            // Reset timeline slider state for new clip
            timelineNormalized = 0f;
            lastAppliedTimeline = -1f;
            // Start auto-restart monitoring if enabled and clip is non-looping
            if (autoRestartEnabled)
            {
                if (restartCoroutine != null)
                {
                    StopCoroutine(restartCoroutine);
                    restartCoroutine = null;
                }
                restartCoroutine = StartCoroutine(MonitorEndAndRestart());
            }
        }
    }

    // Monitor when the current clip ends (for non-looping clips) and restart it after a delay.
    private System.Collections.IEnumerator MonitorEndAndRestart()
    {
        if (audioSource == null || audioSource.clip == null)
            yield break;

        // Ensure AudioSource isn't set to loop when we're using the coroutine
        audioSource.loop = false;

        AudioClip watchedClip = audioSource.clip;

        // Wait until the clip stops playing (exit when clip changed or source destroyed)
        while (audioSource != null && audioSource.clip == watchedClip && audioSource.isPlaying)
            yield return null;

        // If clip changed or source destroyed, abort
        if (audioSource == null || audioSource.clip != watchedClip)
        {
            restartCoroutine = null;
            yield break;
        }

        // Wait the configured delay, then restart the same clip if still present
        if (autoRestartDelay > 0f)
            yield return new WaitForSeconds(autoRestartDelay);

        if (audioSource != null && audioSource.clip == watchedClip)
        {
            audioSource.time = 0f;
            audioSource.Play();
            // reset timeline tracking
            timelineNormalized = 0f;
            lastAppliedTimeline = 0f;
        }

        restartCoroutine = null;
    }

    // Public control to start auto-restart monitoring (optionally set delay)
    public void StartAutoRestart(float delay = -1f)
    {
        autoRestartEnabled = true;
        if (delay >= 0f)
            autoRestartDelay = delay;

        // Ensure AudioSource loop state reflects auto-restart choice immediately
        if (audioSource != null)
            audioSource.loop = false;

        if (restartCoroutine != null)
            StopCoroutine(restartCoroutine);

        restartCoroutine = StartCoroutine(MonitorEndAndRestart());
    }

    // Public control to stop auto-restart monitoring
    public void StopAutoRestart()
    {
        autoRestartEnabled = false;
        if (restartCoroutine != null)
        {
            StopCoroutine(restartCoroutine);
            restartCoroutine = null;
        }
        // Restore looping behaviour when auto-restart is disabled
        if (audioSource != null)
            audioSource.loop = true;
    }

    // Start a fade-out that will ease volume to zero.
    // If `remaining` is provided (time left in clip), the fade duration will be
    // clamped to that remaining time to avoid overshooting.
    public void StartFadeOut(float remaining = -1f)
    {
        if (audioSource == null || audioSource.clip == null)
            return;

        float duration = fadeOutDuration;
        if (remaining > 0f)
            duration = Mathf.Min(duration, Mathf.Max(0.01f, remaining));

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeOutCoroutine(duration));
    }

    // Set the timeline normalized (0..1) from code and apply immediately
    public void SetTimelineNormalized(float normalized)
    {
        timelineNormalized = Mathf.Clamp01(normalized);
        if (audioSource != null && audioSource.clip != null)
        {
            lastAppliedTimeline = timelineNormalized;
            audioSource.time = timelineNormalized * audioSource.clip.length;
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
    }

    private System.Collections.IEnumerator FadeOutCoroutine(float duration)
    {
        if (audioSource == null)
            yield break;

        isFading = true;
        float startVolume = audioSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float eval = (fadeOutCurve != null) ? fadeOutCurve.Evaluate(p) : (1f - p);
            audioSource.volume = startVolume * eval;
            yield return null;
        }

        audioSource.volume = 0f;
        isFading = false;
        fadeCoroutine = null;

        if (stopOnFadeComplete && audioSource != null)
            audioSource.Stop();
    }

    // Convenience: manually trigger fade-out immediately for the current clip.
    public void StartFadeOutNow() => StartFadeOut();
}
