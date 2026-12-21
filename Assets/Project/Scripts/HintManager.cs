using System.Collections.Generic;
using UnityEngine;

public class HintManager : MonoBehaviour
{
    public static HintManager Instance;

    [Header("Fixed Interactables")]
    public Highlightable cupShelf;
    public Highlightable kettle;
    public Highlightable trashCan;
    public List<Highlightable> teabags;
    public List<Highlightable> addOns;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        RefreshHints();
    }

    private void RefreshHints()
    {
        ClearAll();

        // Don't hint anything until a customer has actually placed an order
        if (!OrderManager.Instance.HasOrder())
            return;

        if (!CupManager.Instance.HasCup())
        {
            cupShelf.SetHighlight(true);
            return;
        }

        if (CupManager.Instance.IsCupWrong())
        {
            trashCan.SetHighlight(true);
            return;
        }

        if (!CupManager.Instance.HasTeaState())
        {
            SetGroup(teabags, true);
            if (CupManager.Instance.HasPendingTeabag())
                kettle.SetHighlight(true);
            return;
        }

        SetGroup(addOns, true);

        if (CupManager.Instance.IsCupCorrect())
        {
            Highlightable customerHint = CustomerManager.Instance.CurrentCustomerHighlight;
            if (customerHint != null)
                customerHint.SetHighlight(true);
        }
    }

    private void ClearAll()
    {
        cupShelf.SetHighlight(false);
        kettle.SetHighlight(false);
        trashCan.SetHighlight(false);
        SetGroup(teabags, false);
        SetGroup(addOns, false);

        var current = CustomerManager.Instance != null ? CustomerManager.Instance.CurrentCustomerHighlight : null;
        if (current != null)
            current.SetHighlight(false);
    }

    private void SetGroup(List<Highlightable> group, bool on)
    {
        foreach (var h in group)
            h.SetHighlight(on);
    }
}