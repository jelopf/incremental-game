using System;
using TMPro;
using UnityEngine;

public class RunResultsView : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private GameSession gameSession;
    [SerializeField] private GameObject resultsPanel;

    [Header("Значения статистики")]
    [SerializeField] private TMP_Text completedLevelsText;
    [SerializeField] private TMP_Text earnedCurrencyText;
    [SerializeField] private TMP_Text elapsedTimeText;
    [SerializeField] private TMP_Text cleanedPilesText;
    [SerializeField] private TMP_Text receivedBuffsText;

    private void OnEnable()
    {
        if (gameSession != null)
        {
            gameSession.RunCompleted += ShowResults;
        }
    }

    private void OnDisable()
    {
        if (gameSession != null)
        {
            gameSession.RunCompleted -= ShowResults;
        }
    }

    private void ShowResults(RunResult result)
    {
        completedLevelsText.text = result.CompletedLevels.ToString();
        earnedCurrencyText.text = result.CurrencyPenalty > 0
            ? $"{result.EarnedCurrency} (-{result.CurrencyPenalty})"
            : result.EarnedCurrency.ToString();
        elapsedTimeText.text = TimeSpan
            .FromSeconds(result.ElapsedTime)
            .ToString(@"hh\:mm\:ss");
        cleanedPilesText.text = result.CleanedPiles.ToString();
        receivedBuffsText.text = result.ReceivedBuffs.ToString();

        resultsPanel.SetActive(true);
    }

    public void OnContinueButtonClicked()
    {
        if (gameSession == null)
        {
            Debug.LogError("GameSession не назначен в RunResultsView!");
            return;
        }

        gameSession.ContinueToShop();
    }
}
