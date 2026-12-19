using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ExitDoorController : MonoBehaviour, IInteractable
{
    public event Action OnPlayerEscaped;

    [Header("Puzzle Link")]
    [SerializeField] private EvidenceBoardTask evidenceBoard;

    [Header("Lock Feedback")]
    [SerializeField] private AudioClip lockedRattleClip;
    [SerializeField] private AudioClip unlockClickClip;
    [SerializeField] private Renderer lockIndicatorRenderer;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    private AudioSource audioSource;
    private bool isUnlocked = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        SetIndicatorColor(lockedColor);
    }

    void OnEnable()
    {
        if (evidenceBoard != null)
            evidenceBoard.OnPuzzleCompleted += HandlePuzzleCompleted;
    }

    void OnDisable()
    {
        if (evidenceBoard != null)
            evidenceBoard.OnPuzzleCompleted -= HandlePuzzleCompleted;
    }

    private void HandlePuzzleCompleted()
    {
        isUnlocked = true;
        SetIndicatorColor(unlockedColor);

        if (unlockClickClip != null)
            audioSource.PlayOneShot(unlockClickClip);

        Debug.Log("Exit door unlocked! Interact to escape Apartment 13.");
    }

    public void interact()
    {
        if (!isUnlocked)
        {
            if (lockedRattleClip != null)
                audioSource.PlayOneShot(lockedRattleClip);

            Debug.Log("Exit is sealed. Pin and decode all clues on the Evidence Board first.");
            return;
        }

        Debug.Log("ESCAPED APARTMENT 13!");
        OnPlayerEscaped?.Invoke();
    }

    private void SetIndicatorColor(Color color)
    {
        if (lockIndicatorRenderer != null && lockIndicatorRenderer.material != null)
            lockIndicatorRenderer.material.color = color;
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}