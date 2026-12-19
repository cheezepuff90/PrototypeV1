using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CoffeeMachine : MonoBehaviour, IInteractable
{
    public static bool IsBrewingNoiseActive { get; private set; }
    public event Action<bool> OnBrewStateChanged;

    [Header("Brew Settings")]
    [SerializeField] private float brewTime = 2.5f;
    [SerializeField] private AudioClip brewLoopClip;
    [SerializeField] private AudioClip brewDoneClip;

    private AudioSource audioSource;
    private bool isBrewing = false;
    private float brewTimer = 0f;
    private CoffeeInteract targetMug;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 1f; // 3D kitchen-bounded audio
        audioSource.loop = false;
    }

    void Update()
    {
        if (!isBrewing) return;

        // Abort cleanly if the player dropped/lost the mug mid-brew
        if (targetMug == null || !targetMug.IsHeld())
        {
            CancelBrewing("Brew canceled: mug is no longer held.");
            return;
        }

        brewTimer += Time.deltaTime;
        if (brewTimer >= brewTime)
        {
            FinishBrewing();
        }
    }

    public void interact()
    {
        if (isBrewing)
        {
            Debug.Log("Machine is already brewing...");
            return;
        }

        GameObject holdObj = GameObject.FindWithTag("HoldPoint");
        if (holdObj == null) return;

        CoffeeInteract heldMug = holdObj.GetComponentInChildren<CoffeeInteract>();
        if (heldMug == null)
        {
            Debug.Log("You need to hold a coffee mug to use the machine.");
            return;
        }

        if (heldMug.IsFull)
        {
            Debug.Log("Coffee mug is already full.");
            return;
        }

        targetMug = heldMug;
        StartBrewing();
    }

    void StartBrewing()
    {
        isBrewing = true;
        brewTimer = 0f;
        IsBrewingNoiseActive = true;
        OnBrewStateChanged?.Invoke(true);

        if (brewLoopClip != null)
        {
            audioSource.clip = brewLoopClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        Debug.Log("Started brewing coffee... (Kitchen noise is masking hallway cues)");
    }

    void FinishBrewing()
    {
        StopBrewAudio();
        isBrewing = false;
        IsBrewingNoiseActive = false;
        OnBrewStateChanged?.Invoke(false);

        if (targetMug != null && targetMug.IsHeld())
        {
            targetMug.Refill();
            if (brewDoneClip != null)
            {
                audioSource.PlayOneShot(brewDoneClip);
            }
        }

        targetMug = null;
    }

    void CancelBrewing(string reason)
    {
        StopBrewAudio();
        isBrewing = false;
        brewTimer = 0f;
        targetMug = null;
        IsBrewingNoiseActive = false;
        OnBrewStateChanged?.Invoke(false);
        Debug.Log(reason);
    }

    void StopBrewAudio()
    {
        if (audioSource.isPlaying && audioSource.loop)
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
        }
    }

    void OnDisable()
    {
        if (isBrewing)
        {
            CancelBrewing("Brew canceled: machine disabled.");
        }
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}