using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] private DungeonLevelController dungeonLevelController;
    [SerializeField] private List<DungeonLevelConfig> levelConfigs =
        new List<DungeonLevelConfig>();
    [SerializeField] private LootConfig lootConfig;
    [SerializeField] private PileInteractionController pileInteractionController;

    private EffectSystem effectSystem = new EffectSystem();

    public event Action<ActiveEffect> EffectAdded;

    public event Action EffectsCleared;

    public RunState CurrentRun { get; private set; }
    public event Action<RunResult> RunCompleted;
    public event Action<LootRewardType> LootGenerated;
    public event Action<ItemConfig> ItemGenerated;

    private bool isRunCompleted;
    private bool isCurrencyTransferred;

    private int currentLevelIndex;
    private LootSystem lootSystem = new LootSystem();
    private PlayerProfile playerProfile;

    private void OnEnable()
    {
        if (dungeonLevelController != null)
        {
            dungeonLevelController.LevelCleared += OnLevelCleared;
            dungeonLevelController.PileCleaned += OnPileCleaned;
        }
    }

    private void OnDisable()
    {
        if (dungeonLevelController != null)
        {
            dungeonLevelController.LevelCleared -= OnLevelCleared;
            dungeonLevelController.PileCleaned -= OnPileCleaned;
        }
    }

    private void Start()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();

        if (gameRoot == null)
        {
            Debug.LogError("GameRoot не найден!");
            return;
        }

        playerProfile = gameRoot.Profile;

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
        effectSystem.ClearEffects();
        EffectsCleared?.Invoke();
        dungeonLevelController.InitializeEffects(effectSystem);
        pileInteractionController.Initialize(effectSystem);
        isRunCompleted = false;
        isCurrencyTransferred = false;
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
            CompleteRun();
        }
    }

    private void CompleteRun()
    {
        if (isRunCompleted)
        {
            return;
        }

        isRunCompleted = true;

        RunResult result = new RunResult(CurrentRun);

        Debug.Log("Все три уровня пройдены! Забег завершён.");

        Debug.Log(
            $"Уровни: {result.CompletedLevels} | " +
            $"Валюта: {result.EarnedCurrency} | " +
            $"Время: {result.ElapsedTime:F1} сек. | " +
            $"Убрано кучек: {result.CleanedPiles} | " +
            $"Получено баффов: {result.ReceivedBuffs}"
        );

        RunCompleted?.Invoke(result);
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

    private void OnPileCleaned(Pile pile)
    {
        if (CurrentRun == null)
        {
            return;
        }

        CurrentRun.Statistics.CleanedPiles++;

        AddRunCurrency(pile.Config.Reward);

        GenerateLoot(pile);
    }
    
    public void GenerateLoot(Pile pile)
    {
        if (pile == null || pile.Type != PileType.Loot)
            return;

        if (CurrentRun == null)
            return;

        LootRewardType rewardType = lootSystem.GenerateRewardType();

        LootGenerated?.Invoke(rewardType);

        if (rewardType == LootRewardType.SellableItem)
        {
            ItemConfig item = lootSystem.GenerateItem(lootConfig);

            if (item == null)
            {
                Debug.LogWarning("Не удалось выбрать предмет для награды!");
                return;
            }

            bool added = playerProfile.Inventory.TryAddItem(item);

            if (added)
            {
                ItemGenerated?.Invoke(item);
                Debug.Log($"Предмет добавлен в инвентарь: {item.ItemName}");
            }
            else
            {
                Debug.Log($"Предмет {item.ItemName} не попал в инвентарь: недостаточно места!");
            }

            return;
        }

        EffectConfig effect = lootSystem.GenerateEffect(lootConfig, rewardType);

        if (effect == null)
        {
            Debug.LogWarning($"Не удалось выбрать эффект для награды: {rewardType}");
            return;
        }

        if (rewardType == LootRewardType.Buff)
        {
            CurrentRun.Statistics.ReceivedBuffs++;
        }

        AddEffect(effect);
    }

    private void AddEffect(EffectConfig config)
    {
        if (config == null)
            return;

        if (config.Action == EffectAction.RemoveRandomItemWeight &&
            playerProfile.Inventory.Items.Count == 0)
        {
            Debug.Log("Эффект не сработал: инвентарь пуст.");
            return;
        }

        ActiveEffect effect = effectSystem.AddEffect(config);

        if (effect == null)
            return;

        if (config.Action == EffectAction.RemoveRandomItemWeight)
        {
            playerProfile.Inventory.RemoveWeightFromRandomItem();
        }

        if (config.Action == EffectAction.AddRocks)
        {
            int addedCount = 0;

            for (int i = 0; i < config.ItemCount; i++)
            {
                if (playerProfile.Inventory.TryAddItem(config.Item))
                {
                    addedCount++;
                }
                else
                {
                    break;
                }
            }
        }

        if (config.Action == EffectAction.AddRunCurrency)
        {
            AddRunCurrency(config.CurrencyAmount);
        }

        EffectAdded?.Invoke(effect);
        Debug.Log($"Получен эффект: {config.EffectName} x{effect.StackCount}");
    }

    public bool TryTransferRunCurrencyToProfile()
    {
        if (!isRunCompleted || isCurrencyTransferred ||
            CurrentRun == null || playerProfile == null)
        {
            return false;
        }

        playerProfile.AddCoins(CurrentRun.RunCurrency);
        CurrentRun.RunCurrency = 0;
        isCurrencyTransferred = true;

        Debug.Log($"Валюта перенесена в кошелёк: {playerProfile.Coins}");

        return true;
    }

    public void ContinueToShop()
    {
        if (!TryTransferRunCurrencyToProfile())
        {
            Debug.LogWarning("Не удалось перейти в лавку: валюта уже перенесена или забег не завершён.");
            return;
        }

        SceneManager.LoadScene("ShopScene");
    }
}
