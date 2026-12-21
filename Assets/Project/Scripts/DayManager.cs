using UnityEngine;
using TMPro;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    [Header("Day Settings")]
    public int customersPerDay = 5;
    private int customersServedThisDay = 0;
    private int currentDay = 1;

    [Header("Day Counter UI (always visible)")]
    public TMP_Text dayCounterText;

    [Header("End of Day UI")]
    public GameObject endOfDayPanel;
    public TMP_Text summaryText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (endOfDayPanel != null)
            endOfDayPanel.SetActive(false);

        UpdateDayCounterUI();
    }

    public bool IsDayComplete() => customersServedThisDay >= customersPerDay;

    public int GetCurrentDay() => currentDay;

    public void RecordCustomerServed()
    {
        customersServedThisDay++;

        if (IsDayComplete())
            ShowEndOfDay();
    }

    private void ShowEndOfDay()
    {
        int correct = ScoreManager.Instance.GetCorrectCount();
        int total = ScoreManager.Instance.GetTotalServed();
        float accuracy = ScoreManager.Instance.GetAccuracy();

        if (summaryText != null)
            summaryText.text = $"Day {currentDay} complete!\n{total} customers served\n{correct} correct orders\n{accuracy:F0}% accuracy";

        if (endOfDayPanel != null)
            endOfDayPanel.SetActive(true);
    }

    // Hook this up to a "Next Day" button's OnClick
    public void StartNextDay()
    {
        currentDay++;
        customersServedThisDay = 0;
        ScoreManager.Instance.ResetScore(); // fresh accuracy each day; drop this line if you want it cumulative instead

        if (endOfDayPanel != null)
            endOfDayPanel.SetActive(false);

        UpdateDayCounterUI();
        CustomerManager.Instance.SpawnNextCustomer();
    }

    private void UpdateDayCounterUI()
    {
        if (dayCounterText != null)
            dayCounterText.text = $"Day {currentDay}";
    }
}