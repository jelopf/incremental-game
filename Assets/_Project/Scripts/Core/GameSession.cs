using System.Collections.Generic;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] private DungeonLevelController dungeonLevelController;
    [SerializeField] private List<DungeonLevelConfig> levelConfigs =
        new List<DungeonLevelConfig>();

    public RunState CurrentRun { get; private set; }

    private int currentLevelIndex;

    private void OnEnable()
    {
        if (dungeonLevelController != null)
        {
            dungeonLevelController.LevelCleared += OnLevelCleared;
        }
    }

    private void OnDisable()
    {
        if (dungeonLevelController != null)
        {
            dungeonLevelController.LevelCleared -= OnLevelCleared;
        }
    }

    private void Start()
    {
        StartNewRun();
    }

    private void Update()
    {
        UpdateRunTime(Time.deltaTime);
    }

    public void StartNewRun()
    {
        if (levelConfigs.Count != 3)
        {
            Debug.LogError("Для забега должны быть настроены три уровня!");
            return;
        }

        CurrentRun = new RunState();
        currentLevelIndex = 0;

        LoadCurrentLevel();

        Debug.Log("Новый забег начался!");
    }

    private void LoadCurrentLevel()
    {
        CurrentRun.Depth = currentLevelIndex + 1;
        dungeonLevelController.LoadLevel(levelConfigs[currentLevelIndex]);

        Debug.Log($"Загружен уровень {CurrentRun.Depth}");
    }

    private void OnLevelCleared()
    {
        CurrentRun.Statistics.CompletedLevels++;

        if (currentLevelIndex < levelConfigs.Count - 1)
        {
            currentLevelIndex++;
            LoadCurrentLevel();
        }
        else
        {
            Debug.Log("Все три уровня пройдены! Забег завершён.");
        }
    }

    public void AddRunCurrency(int amount)
    {
        if (CurrentRun == null || amount <= 0)
        {
            return;
        }

        CurrentRun.RunCurrency += amount;
    }

    public void UpdateRunTime(float deltaTime)
    {
        if (CurrentRun == null)
        {
            return;
        }

        CurrentRun.ElapsedTime += deltaTime;
    }
}
