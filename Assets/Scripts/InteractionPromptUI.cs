using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private InteractionSystem interactionSystem;
    [SerializeField] private GameObject promptObject;

    private bool isVisible = false;

    void Awake()
    {
        if (promptObject != null) promptObject.SetActive(false);
    }

    void Update()
    {
        if (promptObject == null) return;

        bool shouldShow = interactionSystem != null
            && interactionSystem.current != null
            && Time.timeScale > 0f;

        if (shouldShow != isVisible)
        {
            isVisible = shouldShow;
            promptObject.SetActive(shouldShow);
        }
    }
}
