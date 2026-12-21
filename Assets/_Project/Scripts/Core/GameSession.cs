using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Collections;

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
    private TalentSystem talentSystem;

    private class CurrencyPenalty
    {
        public float LossPercent;
        public int LevelsRemaining;
    }

    private List<CurrencyPenalty> activeCurrencyPenalties =
        new List<CurrencyPenalty>();

    private Coroutine forcedExitCoroutine;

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
        talentSystem = gameRoot.Talents;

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
        activeCurrencyPenalties.Clear();
        EffectsCleared?.Invoke();
        dungeonLevelController.InitializeSystems(
            effectSystem,
            talentSystem
        );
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

        for (int i = activeCurrencyPenalties.Count - 1; i >= 0; i--)
        {
            activeCurrencyPenalties[i].LevelsRemaining--;

            if (activeCurrencyPenalties[i].LevelsRemaining <= 0)
            {
                activeCurrencyPenalties.RemoveAt(i);
            }
        }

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

    private void UpdateCurrencyPenalties()
    {
        for (int i = activeCurrencyPenalties.Count - 1; i >= 0; i--)
        {
            activeCurrencyPenalties[i].LevelsRemaining--;

            if (activeCurrencyPenalties[i].LevelsRemaining <= 0)
            {
                activeCurrencyPenalties.RemoveAt(i);
            }
        }
    }

    private void CompleteRun()
    {
        if (isRunCompleted)
        {
            return;
        }

        isRunCompleted = true;

        if (forcedExitCoroutine != null)
        {
            StopCoroutine(forcedExitCoroutine);
            forcedExitCoroutine = null;
        }

        dungeonLevelController.CancelCleaning();

        int currencyPenalty = CalculateCurrencyPenalty();

        RunResult result = new RunResult(CurrentRun, currencyPenalty);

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

    public void ExitRun()
    {
        if (isRunCompleted || CurrentRun == null)
            return;

        Debug.Log("Игрок завершил забег досрочно.");

        CompleteRun();
    }

    private IEnumerator ForceExitAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        forcedExitCoroutine = null;

        if (!isRunCompleted)
        {
            CompleteRun();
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

        LootRewardType rewardType = lootSystem.GenerateRewardType(talentSystem);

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

        if (config.Action == EffectAction.ForceExitDungeon &&
            effectSystem.HasEffectAction(EffectAction.ForceExitDungeon))
        {
            return;
        }

        if (config.Action == EffectAction.RemoveRandomItemWeight &&
            playerProfile.Inventory.Items.Count == 0)
        {
            Debug.Log("Эффект не сработал: инвентарь пуст.");
            return;
        }

        ActiveEffect effect = effectSystem.AddEffect(config);

        if (config.Action == EffectAction.ForceExitDungeon)
        {
            forcedExitCoroutine = StartCoroutine(
                ForceExitAfterDelay(config.ExitDelay)
            );
        }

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

        if (config.Action == EffectAction.LoseCurrencyOnExit)
        {
            activeCurrencyPenalties.Add(new CurrencyPenalty
            {
                LossPercent = config.CurrencyLossPercent,
                LevelsRemaining = config.DurationLevels
            });
        }

        EffectAdded?.Invoke(effect);
        Debug.Log($"Получен эффект: {config.EffectName} x{effect.StackCount}");
    }

    private int CalculateCurrencyPenalty()
    {
        int payout = CurrentRun.RunCurrency;

        foreach (CurrencyPenalty penalty in activeCurrencyPenalties)
        {
            payout = Mathf.FloorToInt(
                payout * (1f - penalty.LossPercent)
            );
        }

        return CurrentRun.RunCurrency - payout;
    }

    public bool TryTransferRunCurrencyToProfile()
    {
        if (!isRunCompleted || isCurrencyTransferred ||
            CurrentRun == null || playerProfile == null)
        {
            return false;
        }

        int penalty = CalculateCurrencyPenalty();
        int payout = CurrentRun.RunCurrency - penalty;

        playerProfile.AddCoins(payout);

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
