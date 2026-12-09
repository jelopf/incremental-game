using TMPro;
using UnityEngine;

public class MoneyView : MonoBehaviour
{
    [SerializeField] private GameSession gameSession;
    [SerializeField] private TMP_Text moneyText;

    private void Start()
    {
        UpdateMoney();
    }

    private void Update()
    {
        UpdateMoney();
    }

    private void UpdateMoney()
    {
        if (gameSession == null || moneyText == null ||
            gameSession.CurrentRun == null)
        {
            return;
        }

        moneyText.text = gameSession.CurrentRun.RunCurrency.ToString();
    }
}
