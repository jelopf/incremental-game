using System;
using TMPro;
using UnityEngine;

public class LevelInfoView : MonoBehaviour
{
    [SerializeField] private DungeonLevelController levelController;
    [SerializeField] private GameSession gameSession;

    [SerializeField] private TMP_Text cleanedCountText;
    [SerializeField] private TMP_Text cleaningProgressText;
    [SerializeField] private TMP_Text playingTimeText;

    private void Update()
    {
        UpdateLevelInfo();
        UpdatePlayingTime();
    }

    private void UpdateLevelInfo()
    {
        if (levelController == null)
        {
            return;
        }

        cleanedCountText.text =
            $"Кучек очищено в этой комнате: {levelController.CleanedPiles}/{levelController.TotalPiles}";

        cleaningProgressText.text =
            $"Прогресс очистки: {Mathf.FloorToInt(levelController.CleaningProgress)}%";
    }

    private void UpdatePlayingTime()
    {
        if (gameSession == null || gameSession.CurrentRun == null)
        {
            return;
        }

        TimeSpan time = TimeSpan.FromSeconds(
            gameSession.CurrentRun.ElapsedTime
        );

        playingTimeText.text =
            $"Время прохождения: {time:hh\\:mm\\:ss}";
    }
}
