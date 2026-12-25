using UnityEngine;

public class CoffeeInteract : MonoBehaviour, IInteractable
{
    [Header("Coffee Settings")]
    [SerializeField] private int maxSips = 3;
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private KeyCode dropKey = KeyCode.Q;

    [Header("Coffee Effects")]
    [SerializeField] private float fatigueReductionPerSip = 25f;
    [SerializeField] private float protectionSecondsPerSip = 10f;

    private PlayerFatigue playerFatigue;
    private int currentSips;
    private Rigidbody rb;
    private Collider col;
    private bool isHeld = false;
    private Transform holdPoint;

    public int CurrentSips => currentSips;
    public int MaxSips => maxSips;
    public bool IsFull => currentSips >= maxSips;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        currentSips = maxSips;
    }

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerFatigue = player.GetComponent<PlayerFatigue>();
        }
    }

    void Update()
    {
        if (!isHeld) return;

        if (holdPoint != null)
        {
            transform.position = Vector3.Lerp(transform.position, holdPoint.position, Time.deltaTime * followSpeed);
            transform.rotation = Quaternion.Lerp(transform.rotation, holdPoint.rotation, Time.deltaTime * followSpeed);
        }

        if (Input.GetKeyDown(dropKey) && !EvidenceBoardTask.ShouldSuppressDrop) Drop();
        if (Input.GetMouseButtonDown(0)) Drink();
    }

    void Drink()
    {
        if (currentSips > 0)
        {
            currentSips--;

            if (playerFatigue != null)
            {
                playerFatigue.ApplyCoffeeEffect(fatigueReductionPerSip, protectionSecondsPerSip);
            }

            Debug.Log(currentSips <= 0
                ? "Coffee mug empty. Refill at the machine or drop with Q."
                : $"Fatigue restored. Sips remaining: {currentSips}/{maxSips}");
        }
        else
        {
            Debug.Log("Mug is empty. Refill at the machine or press Q to drop.");
        }
    }

    public void interact()
    {
        if (!isHeld) Pickup();
    }

    void Pickup()
    {
        GameObject holdObj = GameObject.FindWithTag("HoldPoint");
        if (holdObj == null)
        {
            Debug.LogWarning("Create a GameObject tagged 'HoldPoint' on your camera.");
            return;
        }

        // Enforce single-hand friction across clues and mugs
        if (holdObj.transform.childCount > 0)
        {
            Debug.Log("HoldPoint is already occupied. Drop your current item first (Q).");
            return;
        }

        holdPoint = holdObj.transform;
        transform.SetParent(holdPoint);
        isHeld = true;

        if (rb != null) rb.isKinematic = true;
        if (col != null) col.enabled = false;
    }

    public void Drop()
    {
        if (!isHeld) return;

        isHeld = false;
        transform.SetParent(null);
        holdPoint = null;

        if (rb != null) rb.isKinematic = false;
        if (col != null) col.enabled = true;
    }

    public bool IsHeld() => isHeld;

    public bool Refill()
    {
        if (currentSips < maxSips)
        {
            currentSips = maxSips;
            Debug.Log($"Coffee refilled! Sips: {currentSips}/{maxSips}");
            return true;
        }

        Debug.Log("Coffee mug is already full.");
        return false;
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}