using UnityEngine;

public class CoinPopup : MonoBehaviour
{
    public static CoinPopup Instance;

    [Header("Popups")]
    public PopupText payPopup;
    public PopupText tipPopup;

    [Header("Colors")]
    public Color payColor = new Color(0.36f, 0.25f, 0.2f); // warm brown, matches your palette
    public Color tipColor = new Color(0.85f, 0.65f, 0.13f); // gold, makes tips feel special

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowEarnings(int pay, int tip)
    {
        if (payPopup != null)
            payPopup.Play($"+{pay} coins", payColor);

        if (tip > 0 && tipPopup != null)
            tipPopup.Play($"+{tip} tip!", tipColor);
    }
}