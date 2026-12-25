using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingScreenController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyStalker enemyStalker;
    [SerializeField] private ExitDoorController exitDoorController;
    [SerializeField] private MonoBehaviour playerMovementCC;
    [SerializeField] private MonoBehaviour cameraController;

    [Header("UI Panels")]
    [SerializeField] private GameObject escapePanel;
    [SerializeField] private GameObject gameOverPanel;

    private bool hasEnded = false;

    void Awake()
    {
        if (escapePanel != null) escapePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void OnEnable()
    {
        if (enemyStalker != null) enemyStalker.OnPlayerCaught += HandleCaught;
        if (exitDoorController != null) exitDoorController.OnPlayerEscaped += HandleEscaped;
    }

    void OnDisable()
    {
        if (enemyStalker != null) enemyStalker.OnPlayerCaught -= HandleCaught;
        if (exitDoorController != null) exitDoorController.OnPlayerEscaped -= HandleEscaped;
    }

    private void HandleEscaped()
    {
        if (hasEnded) return;
        hasEnded = true;

        if (enemyStalker != null) enemyStalker.StopStalker();
        ShowEnding(escapePanel);
    }

    private void HandleCaught()
    {
        if (hasEnded) return;
        hasEnded = true;

        ShowEnding(gameOverPanel);
    }

    private void ShowEnding(GameObject panel)
    {
        if (playerMovementCC != null) playerMovementCC.enabled = false;
        if (cameraController != null) cameraController.enabled = false;

        if (panel != null) panel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
