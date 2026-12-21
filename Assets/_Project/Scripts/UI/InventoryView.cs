using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryView : MonoBehaviour
{
    [Header("Inventory Grid")]
    [SerializeField] private Transform slotsParent;
    [SerializeField] private InventoryItemSlotView slotPrefab;

    [Header("Weight")]
    [SerializeField] private TMP_Text currentWeightText;
    [SerializeField] private TMP_Text maxWeightText;

    [Header("Selected Item")]
    [SerializeField] private UnityEngine.UI.Image selectedItemIcon;
    [SerializeField] private TMP_Text selectedItemDescription;

    [SerializeField] private Slider slider;

    private Inventory inventory;

    private int selectedItemIndex = -1;
    public int SelectedItemIndex { get { return selectedItemIndex; } }

    public void Initialize(Inventory inventory)
    {
        if (this.inventory != null)
        {
            this.inventory.OnInventoryChanged -= Refresh;
        }

        this.inventory = inventory;

        if (this.inventory != null)
        {
            this.inventory.OnInventoryChanged += Refresh;
        }

        selectedItemIndex = -1;

        Refresh();
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        if (inventory == null || slotsParent == null)
            return;

        RefreshSlots();
        RefreshWeight();
        RefreshSelectedItem();
        RefreshSliderValues();
    }

    private void RefreshSlots()
    {
        if (slotsParent == null)
            return;

        for (int i = slotsParent.childCount - 1; i >= 0; i--)
            Destroy(slotsParent.GetChild(i).gameObject);

        for (int i = 0; i < inventory.Items.Count; i++)
        {
            int index = i;
            InventoryItemSlotView slot = Instantiate(slotPrefab, slotsParent);
            slot.Initialize(inventory.Items[i], _ => SelectItem(index));
        }
    }

    private void RefreshWeight()
    {
        currentWeightText.text = inventory.CurrentWeight.ToString("0.#");
        maxWeightText.text = $"Max. {inventory.MaxWeight:0.#}";
    }

    private void SelectItem(int index)
    {
        selectedItemIndex = index;
        RefreshSelectedItem();
    }

    private void RefreshSelectedItem()
    {
        bool hasSelection =
            selectedItemIndex >= 0 &&
            selectedItemIndex < inventory.Items.Count;

        selectedItemIcon.enabled = hasSelection;
        selectedItemDescription.text = "";

        if (!hasSelection)
            return;

        ItemConfig item = inventory.Items[selectedItemIndex];

        selectedItemIcon.sprite = item.Icon;
        selectedItemDescription.text = item.Description;
    }

    private void RefreshSliderValues()
    {
        if (this.slider == null)
            return;
        slider.maxValue = inventory.MaxWeight;
        slider.value = inventory.CurrentWeight;
    }
}
