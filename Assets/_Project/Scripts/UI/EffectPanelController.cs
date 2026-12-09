using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EffectPanelController : MonoBehaviour
{
    [SerializeField] private GameSession gameSession;
    [SerializeField] private Transform effectGrid;
    [SerializeField] private EffectItemView effectItemPrefab;
    [SerializeField] private GridLayoutGroup gridLayout;
    [SerializeField] private Button expandButton;

    private Dictionary<EffectConfig, EffectItemView> effectItems =
        new Dictionary<EffectConfig, EffectItemView>();

    private void OnEnable()
    {
        if (gameSession != null)
        {
            gameSession.EffectAdded += AddEffect;
            gameSession.EffectsCleared += ClearEffects;
        }

        if (expandButton != null)
        {
            expandButton.onClick.AddListener(ToggleExpanded);
        }
    }

    private void OnDisable()
    {
        if (gameSession != null)
        {
            gameSession.EffectAdded -= AddEffect;
            gameSession.EffectsCleared -= ClearEffects;
            expandButton.onClick.RemoveListener(ToggleExpanded);
        }

        if (expandButton != null)
        {
            expandButton.onClick.RemoveListener(ToggleExpanded);
        }
    }

    private void AddEffect(ActiveEffect effect)
    {
        if (effect == null || effect.Config == null)
        {
            return;
        }

        if (effectItems.ContainsKey(effect.Config))
        {
            return;
        }

        EffectItemView item = Instantiate(effectItemPrefab, effectGrid);
        item.Initialize(effect);

        effectItems.Add(effect.Config, item);
    }

    private void ClearEffects()
    {
        foreach (EffectItemView item in effectItems.Values)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        effectItems.Clear();
    }

    private bool isExpanded;

    private void ToggleExpanded()
    {
        isExpanded = !isExpanded;

        gridLayout.constraintCount = isExpanded ? 4 : 1;
    }
}
