using System;
using UnityEngine;

public class EvidenceBoardTask : MonoBehaviour, IInteractable
{
    [Header("Escape Puzzle Progress")]
    [SerializeField] private int totalCluesRequired = 3;
    [SerializeField] private float decodeSpeed = 20f; // Progress % per second while actively decoding
    [SerializeField] private float progressPerClue = 33.34f;

    [Header("Vulnerability & Stance")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private MonoBehaviour playerMovementCC;
    [SerializeField] private PlayerFatigue playerFatigue;
    [SerializeField] private float vulnerabilityHeightOffset = -0.35f;
    [SerializeField] private KeyCode exitKey = KeyCode.Escape;
    [SerializeField] private KeyCode altExitKey = KeyCode.Q;

    public event Action OnPuzzleCompleted;
    public bool PuzzleSolved => puzzleSolved;
    public static bool ShouldSuppressDrop => isAnyPlayerAtBoard || Time.frameCount == lastBoardExitFrame;

    private static bool isAnyPlayerAtBoard = false;
    private static int lastBoardExitFrame = -1;

    private int cluesPinned = 0;
    private float currentProgress = 0f;
    private bool isWorkingOnBoard = false;
    private bool puzzleSolved = false;

    void Awake()
    {
        if (playerFatigue == null && playerMovementCC != null)
        {
            playerFatigue = playerMovementCC.GetComponent<PlayerFatigue>();
        }
    }

    void Update()
    {
        if (!isWorkingOnBoard || puzzleSolved) return;

        // Tick progress while focused at the board
        float maxAllowedProgress = Mathf.Clamp((cluesPinned + 1) * progressPerClue, 0f, 100f);
        if (currentProgress < maxAllowedProgress)
        {
            currentProgress = Mathf.MoveTowards(currentProgress, maxAllowedProgress, decodeSpeed * Time.deltaTime);
        }

        if (currentProgress >= 100f && cluesPinned >= totalCluesRequired)
        {
            currentProgress = 100f;
            CompleteEscapePuzzle();
            return;
        }

        if (Input.GetKeyDown(exitKey) || Input.GetKeyDown(altExitKey))
        {
            ExitBoard();
        }
    }

    public void interact()
    {
        if (puzzleSolved)
        {
            Debug.Log("All evidence decoded! Head to the sealed exit.");
            return;
        }

        // Check if the player is holding a CluePickup
        CluePickup heldClue = FindHeldClue();
        if (heldClue != null && cluesPinned < totalCluesRequired)
        {
            PinClue(heldClue);
            return;
        }

        // Otherwise toggle the vulnerable working stance at the board
        if (!isWorkingOnBoard)
        {
            EnterBoard();
        }
        else
        {
            ExitBoard();
        }
    }

    private CluePickup FindHeldClue()
    {
        CluePickup[] clues = FindObjectsByType<CluePickup>(FindObjectsSortMode.None);
        foreach (CluePickup clue in clues)
        {
            if (clue.IsHeld)
            {
                return clue;
            }
        }
        return null;
    }

    private void PinClue(CluePickup clue)
    {
        clue.ConsumeAtBoard();
        cluesPinned++;
        Debug.Log($"Pinned '{clue.ClueTitle}' ({cluesPinned}/{totalCluesRequired}). Progress saved at {Mathf.Round(currentProgress)}%.");
    }

    private void EnterBoard()
    {
        isWorkingOnBoard = true;
        isAnyPlayerAtBoard = true;

        if (playerFatigue != null)
        {
            playerFatigue.isWorking = true;
        }

        if (playerMovementCC != null)
        {
            playerMovementCC.enabled = false;
        }

        if (playerTransform != null)
        {
            playerTransform.position += new Vector3(0f, vulnerabilityHeightOffset, 0f);
        }

        Debug.Log("Focused on Evidence Board: Movement locked, posture lowered.");
    }

    private void ExitBoard()
    {
        if (!isWorkingOnBoard) return;

        isWorkingOnBoard = false;
        isAnyPlayerAtBoard = false;
        lastBoardExitFrame = Time.frameCount;

        if (playerFatigue != null)
        {
            playerFatigue.isWorking = false;
        }

        if (playerTransform != null)
        {
            playerTransform.position -= new Vector3(0f, vulnerabilityHeightOffset, 0f);
        }

        if (playerMovementCC != null)
        {
            playerMovementCC.enabled = true;
        }

        Debug.Log($"Stepped back from Evidence Board. Progress retained: {Mathf.Round(currentProgress)}%.");
    }

    private void CompleteEscapePuzzle()
    {
        puzzleSolved = true;
        ExitBoard();
        OnPuzzleCompleted?.Invoke();
        Debug.Log("ESCAPE CLUES COMPLETE: The exit code/key location is revealed!");
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}