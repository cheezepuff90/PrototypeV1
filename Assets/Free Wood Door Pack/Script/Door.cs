using UnityEngine;

namespace DoorScript
{
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Collider))]
    public class Door : MonoBehaviour, IInteractable
    {
        public bool open;
        public float smooth = 1.0f;

        [Header("Door Angles")]
        [SerializeField] private float doorOpenAngle = 90.0f;
        [SerializeField] private float doorCloseAngle = 0.0f;

        public AudioSource asource;
        public AudioClip openDoor, closeDoor;

        [Header("The Hinge Pivot")]
        [SerializeField] private Transform hingeParent; // Drag the parent DoorHinge here (or leave empty to auto-use parent)

        private float initialYRotation;

        void Start()
        {
            asource = GetComponent<AudioSource>();

            if (hingeParent == null)
            {
                hingeParent = transform.parent;
            }

            if (hingeParent != null)
            {
                initialYRotation = hingeParent.localEulerAngles.y;
            }
        }

        void Update()
        {
            if (hingeParent == null) return;

            float targetAngle = open
                ? initialYRotation + doorOpenAngle
                : initialYRotation + doorCloseAngle;

            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            hingeParent.localRotation = Quaternion.Slerp(
                hingeParent.localRotation,
                targetRotation,
                Time.deltaTime * 5f * smooth
            );
        }

        public void OpenDoor()
        {
            open = !open;
            if (asource != null)
            {
                AudioClip clipToPlay = open ? openDoor : closeDoor;
                if (clipToPlay != null)
                {
                    asource.PlayOneShot(clipToPlay);
                }
            }
        }

        public void interact()
        {
            OpenDoor();
        }

        public void OnHover() { }
        public void OnHoverExit() { }
    }
}