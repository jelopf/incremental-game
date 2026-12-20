using System;
using UnityEngine;
using UnityEngine.UI;

public enum TalentNodeState
{
    Active,
    Available,
    Locked
}

public class TalentNodeView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    [Header("Colors")]
    [SerializeField] private Color activeColor = Color.green;
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color lockedColor = Color.gray;

    public event Action<TalentType> Selected;

    private TalentType talentType;

    private void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClick);
    }

    public void Initialize(TalentConfig config, TalentNodeState state)
    {
        if (config == null)
            return;

        talentType = config.Type;

        iconImage.sprite = config.Icon;
        iconImage.enabled = config.Icon != null;

        switch (state)
        {
            case TalentNodeState.Active:
                backgroundImage.color = activeColor;
                break;

            case TalentNodeState.Available:
                backgroundImage.color = availableColor;
                break;

            case TalentNodeState.Locked:
                backgroundImage.color = lockedColor;
                break;
        }
    }

    private void OnClick()
    {
        Selected?.Invoke(talentType);
    }
}
