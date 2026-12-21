using UnityEngine;
using TMPro;

public class InstructionsPanel : MonoBehaviour
{
    public static InstructionsPanel Instance;

    [Header("UI")]
    public TMP_Text instructionText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        RefreshInstruction();
    }

    private void RefreshInstruction()
    {
        if (instructionText == null) return;

        if (!OrderManager.Instance.HasOrder())
        {
            instructionText.text = "Waiting for a customer...";
            return;
        }

        if (!CupManager.Instance.HasCup())
        {
            instructionText.text = "1. Click the cup shelf to grab a cup";
            return;
        }

        if (!CupManager.Instance.HasTeaState())
        {
            if (CupManager.Instance.HasPendingTeabag())
                instructionText.text = "3. Click the kettle to brew";
            else
                instructionText.text = "2. Click a teabag";
            return;
        }

        instructionText.text = "4. Add extras if needed, then click the customer to serve!";
    }
}