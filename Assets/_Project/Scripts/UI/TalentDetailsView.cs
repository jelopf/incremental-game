using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class TalentDetailsView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TMP_Text purchaseButtonText;

    public event Action PurchaseRequested;

    private void Awake()
    {
        purchaseButton.onClick.AddListener(OnPurchaseClicked);
    }

    private void OnDestroy()
    {
        if (purchaseButton != null)
            purchaseButton.onClick.RemoveListener(OnPurchaseClicked);
    }

    private void OnPurchaseClicked()
    {
        PurchaseRequested?.Invoke();
    }

    public void Show(TalentConfig config, int currentLevel, int cost,
        bool isUnlocked, bool canPurchase)
    {
        if (config == null)
            return;

        iconImage.sprite = config.Icon;
        iconImage.enabled = config.Icon != null;

        nameText.text = config.TalentName;
        descriptionText.text = config.Description;

        if (currentLevel >= config.MaxLevel)
        {
            purchaseButtonText.text = "Max";
        }
        else
        {
            purchaseButtonText.text = $"{cost} монет";
        }

        purchaseButton.interactable = canPurchase;
    }

    public void Hide()
    {
        iconImage.sprite = null;
        iconImage.enabled = false;

        nameText.text = "";
        descriptionText.text = "";
        purchaseButtonText.text = "";

        purchaseButton.interactable = false;
    }
}
