using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    [Header("UI")]
    public TMP_Text coinText;

    private int totalCoins = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddEarnings(int pay, int tip)
    {
        AudioManager.Instance.PlayCoin();
        totalCoins += pay + tip;
        UpdateUI();

        if (CoinPopup.Instance != null)
            CoinPopup.Instance.ShowEarnings(pay, tip);
    }

    public int GetTotalCoins() => totalCoins;

    private void UpdateUI()
    {
        if (coinText != null)
            coinText.text = $"{totalCoins} coins";
    }
}