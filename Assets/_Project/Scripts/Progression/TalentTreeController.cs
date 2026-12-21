using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TalentNodeEntry
{
    public TalentNodeView Node;
    public TalentConfig Config;
}

public class TalentTreeController : MonoBehaviour
{
    [Header("Узлы дерева")]
    [SerializeField] private List<TalentNodeEntry> nodes =
        new List<TalentNodeEntry>();

    [Header("Панель информации")]
    [SerializeField] private TalentDetailsView detailsView;

    private TalentSystem talentSystem;
    private TalentType selectedTalent;
    private bool hasSelection;

    private void Start()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();

        if (gameRoot == null)
        {
            Debug.LogError("GameRoot не найден!");
            return;
        }

        talentSystem = gameRoot.Talents;

        if (talentSystem == null)
        {
            Debug.LogError("TalentSystem не найден в GameRoot!");
            return;
        }

        foreach (TalentNodeEntry entry in nodes)
        {
            if (entry.Node == null || entry.Config == null)
                continue;

            entry.Node.Selected += OnTalentSelected;
        }

        detailsView.PurchaseRequested += OnPurchaseRequested;
        talentSystem.TalentPurchased += OnTalentPurchased;

        RefreshNodes();
        detailsView.Hide();
    }

    private void OnDestroy()
    {
        foreach (TalentNodeEntry entry in nodes)
        {
            if (entry.Node != null)
                entry.Node.Selected -= OnTalentSelected;
        }

        if (detailsView != null)
            detailsView.PurchaseRequested -= OnPurchaseRequested;

        if (talentSystem != null)
            talentSystem.TalentPurchased -= OnTalentPurchased;
    }

    private void OnTalentSelected(TalentType type)
    {
        selectedTalent = type;
        hasSelection = true;

        RefreshDetails();
    }

    private void OnPurchaseRequested()
    {
        if (!hasSelection || talentSystem == null)
            return;

        talentSystem.TryPurchase(selectedTalent);
    }

    private void OnTalentPurchased(TalentType type)
    {
        RefreshNodes();
        RefreshDetails();
    }

    private void RefreshNodes()
    {
        foreach (TalentNodeEntry entry in nodes)
        {
            if (entry.Node == null || entry.Config == null)
                continue;

            TalentType type = entry.Config.Type;
            int level = talentSystem.GetCurrentLevel(type);

            TalentNodeState state;

            if (level > 0)
                state = TalentNodeState.Active;
            else if (talentSystem.IsUnlocked(type))
                state = TalentNodeState.Available;
            else
                state = TalentNodeState.Locked;

            entry.Node.Initialize(entry.Config, state);
        }
    }

    private void RefreshDetails()
    {
        TalentConfig config = talentSystem.GetTalentConfig(selectedTalent);

        if (config == null)
        {
            detailsView.Hide();
            return;
        }

        int level = talentSystem.GetCurrentLevel(selectedTalent);
        int cost = config.GetCost(level);

        bool isUnlocked = talentSystem.IsUnlocked(selectedTalent);
        bool canPurchase = talentSystem.CanPurchase(
            selectedTalent, out _
        );

        detailsView.Show(
            config,
            level,
            cost,
            isUnlocked,
            canPurchase
        );
    }
}
