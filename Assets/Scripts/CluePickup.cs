using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class CluePickup : MonoBehaviour, IInteractable
{
    [Header("Clue Info")]
    [SerializeField] private string clueId = "Clue_01";
    [SerializeField] private string clueTitle = "Torn Tenant Note";

    [Header("Hold Settings")]
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private KeyCode dropKey = KeyCode.Q;

    private Rigidbody rb;
    private Collider col;
    private Transform holdPoint;
    private bool isHeld = false;
    private bool isCollected = false;

    public string ClueId => clueId;
    public string ClueTitle => clueTitle;
    public bool IsHeld => isHeld;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    void Update()
    {
        if (!isHeld || isCollected) return;

        if (holdPoint != null)
        {
            transform.position = Vector3.Lerp(transform.position, holdPoint.position, Time.deltaTime * followSpeed);
            transform.rotation = Quaternion.Lerp(transform.rotation, holdPoint.rotation, Time.deltaTime * followSpeed);
        }

        if (Input.GetKeyDown(dropKey) && !EvidenceBoardTask.ShouldSuppressDrop)
        {
            Drop();
        }
    }

    public void interact()
    {
        if (isCollected) return;

        if (!isHeld)
        {
            Pickup();
        }
    }

    public void Pickup()
    {
        GameObject holdObj = GameObject.FindWithTag("HoldPoint");
        if (holdObj == null)
        {
            Debug.LogWarning("No object tagged 'HoldPoint' found in scene.");
            return;
        }

        // Prevent holding two items at once on the single HoldPoint
        if (holdObj.transform.childCount > 0)
        {
            Debug.Log("HoldPoint is already occupied. Drop your current item first (Q).");
            return;
        }

        holdPoint = holdObj.transform;
        transform.SetParent(holdPoint);
        isHeld = true;

        rb.isKinematic = true;
        col.enabled = false;

        Debug.Log($"Picked up clue: {clueTitle}");
    }

    public void Drop()
    {
        if (!isHeld) return;

        isHeld = false;
        transform.SetParent(null);
        holdPoint = null;

        rb.isKinematic = false;
        col.enabled = true;

        Debug.Log($"Dropped clue: {clueTitle}");
    }

    public void ConsumeAtBoard()
    {
        isCollected = true;
        isHeld = false;
        transform.SetParent(null);
        holdPoint = null;
        gameObject.SetActive(false);
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}