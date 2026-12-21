using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    private int correctCount = 0;
    private int totalServed = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RecordServe(bool wasCorrect)
    {
        totalServed++;
        if (wasCorrect) correctCount++;
    }

    public int GetCorrectCount() => correctCount;
    public int GetTotalServed() => totalServed;

    public float GetAccuracy()
    {
        if (totalServed == 0) return 0f;
        return (float)correctCount / totalServed * 100f;
    }

    public void ResetScore()
    {
        correctCount = 0;
        totalServed = 0;
    }
}