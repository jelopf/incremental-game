using UnityEngine;
using UnityEngine.UI;

public class ProgressBarController : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private void Start()
    {
        Update();
    }

    private void Update()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();
        PlayerProfile profile = gameRoot.Profile;
        Inventory inventory = profile.Inventory;
        slider.maxValue = inventory.MaxWeight;
        slider.value = inventory.CurrentWeight;
    }
}
