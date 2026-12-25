using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FatigueSensoryController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerFatigue playerFatigue;
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private AudioSource breathingSource;
    [SerializeField] private AudioSource phantomAudioSource;

    [Header("Thresholds")]
    [Range(0f, 100f)] [SerializeField] private float warningStart = 75f;
    [Range(0f, 100f)] [SerializeField] private float maxFatigue = 100f;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip heavyBreathingLoop;
    [SerializeField] private AudioClip[] phantomCues; // Knocks, creaks, whispers

    [Header("Phantom Cue Timing")]
    [SerializeField] private Transform[] phantomSpawnPoints; // Hallway door, closets, vents
    [SerializeField] private float minPhantomInterval = 6f;
    [SerializeField] private float maxPhantomInterval = 14f;

    private Vignette vignette;
    private DepthOfField depthOfField;
    private float nextPhantomTimer;

    void Awake()
    {
        if (playerFatigue == null)
            playerFatigue = GetComponentInParent<PlayerFatigue>();

        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            postProcessVolume.profile.TryGet(out vignette);
            postProcessVolume.profile.TryGet(out depthOfField);
        }

        if (breathingSource != null && heavyBreathingLoop != null)
        {
            breathingSource.clip = heavyBreathingLoop;
            breathingSource.loop = true;
        }

        ResetPhantomTimer();
    }

    void Update()
    {
        float fatigue = GetCurrentFatigue();
        float t = Mathf.InverseLerp(warningStart, maxFatigue, fatigue);

        UpdateVisuals(t);
        UpdateBreathing(t);
        UpdatePhantomCues(t, fatigue);
    }

    private float GetCurrentFatigue()
    {
        if (playerFatigue == null) return 0f;
        // Swap this to match your PlayerFatigue property/field (e.g., playerFatigue.CurrentFatigue)
        return playerFatigue.currentFatigue;
    }

    private void UpdateVisuals(float t)
    {
        if (vignette != null)
        {
            vignette.intensity.value = Mathf.Lerp(0.15f, 0.65f, t);
        }

        if (depthOfField != null)
        {
            // Subtle peripheral blur during high exhaustion
            depthOfField.active = t > 0.1f;
        }
    }

    private void UpdateBreathing(float t)
    {
        if (breathingSource == null || heavyBreathingLoop == null) return;

        if (t > 0f)
        {
            if (!breathingSource.isPlaying) breathingSource.Play();
            breathingSource.volume = Mathf.Lerp(0.15f, 0.9f, t);
            breathingSource.pitch = Mathf.Lerp(0.95f, 1.2f, t);
        }
        else if (breathingSource.isPlaying)
        {
            breathingSource.Stop();
        }
    }

    private void UpdatePhantomCues(float t, float fatigue)
    {
        if (fatigue < warningStart || fatigue >= maxFatigue) return;
        if (CoffeeMachine.IsBrewingNoiseActive) return;
        if (phantomAudioSource == null || phantomCues == null || phantomCues.Length == 0) return;

        nextPhantomTimer -= Time.deltaTime * Mathf.Lerp(0.8f, 1.6f, t);
        if (nextPhantomTimer > 0f) return;

        Transform cuePoint = (phantomSpawnPoints != null && phantomSpawnPoints.Length > 0)
            ? phantomSpawnPoints[Random.Range(0, phantomSpawnPoints.Length)]
            : transform;

        phantomAudioSource.transform.position = cuePoint.position;
        AudioClip clip = phantomCues[Random.Range(0, phantomCues.Length)];
        phantomAudioSource.PlayOneShot(clip, Mathf.Lerp(0.4f, 1f, t));

        ResetPhantomTimer();
    }

    private void ResetPhantomTimer()
    {
        nextPhantomTimer = Random.Range(minPhantomInterval, maxPhantomInterval);
    }
}