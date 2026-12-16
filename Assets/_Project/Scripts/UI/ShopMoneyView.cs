using TMPro;
using UnityEngine;

public class ShopMoneyView : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;
    private void Start()
    {
        Update();
    }

    private void Update()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();
        PlayerProfile profile = gameRoot.Profile;
        moneyText.text = profile.Coins.ToString();
    }
}
