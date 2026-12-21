using UnityEngine;
using UnityEngine.UI;

public class ExitConfirmationController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button exitButton;
    [SerializeField] private Button confirmExitButton;
    [SerializeField] private Button cancelButton;

    [Header("Panel")]
    [SerializeField] private GameObject confirmationPanel;

    [Header("Game")]
    [SerializeField] private GameSession gameSession;

    private void Awake()
    {
        exitButton.onClick.AddListener(OpenConfirmation);
        confirmExitButton.onClick.AddListener(ConfirmExit);
        cancelButton.onClick.AddListener(CloseConfirmation);
    }

    private void OnDestroy()
    {
        exitButton.onClick.RemoveListener(OpenConfirmation);
        confirmExitButton.onClick.RemoveListener(ConfirmExit);
        cancelButton.onClick.RemoveListener(CloseConfirmation);
    }

    private void OpenConfirmation()
    {
        confirmationPanel.SetActive(true);
    }

    private void CloseConfirmation()
    {
        confirmationPanel.SetActive(false);
    }

    private void ConfirmExit()
    {
        if (gameSession == null)
        {
            Debug.LogError("GameSession не назначен!");
            return;
        }

        confirmationPanel.SetActive(false);
        gameSession.ExitRun();
    }
}
