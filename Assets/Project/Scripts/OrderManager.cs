using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    public Order currentOrder;
    private bool hasOrder = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GenerateOrder(CustomerProfile profile)
    {
        // 1. Pick a tea, weighted by this customer's preferences
        List<IngredientData> teaOptions = new List<IngredientData>();
        List<float> teaWeights = new List<float>();

        foreach (IngredientPreference pref in profile.preferences)
        {
            if (pref.ingredient == null || !IsAvailable(pref.ingredient)) continue;

            if (pref.ingredient.category == IngredientCategory.Tea)
            {
                teaOptions.Add(pref.ingredient);
                teaWeights.Add(pref.weight);
            }
        }

        if (teaOptions.Count == 0)
        {
            Debug.LogError(profile.customerName + " has no tea in their Preferences list!");
            hasOrder = false;
            return;
        }

        IngredientData tea = WeightedRandom.Choose(teaOptions, teaWeights);

        // 2. Roll for each non-tea ingredient (milk, honey, fruit, syrup...)

        List<IngredientData> extras = new List<IngredientData>();

        foreach (IngredientPreference pref in profile.preferences)
        {
            if (pref.ingredient == null || !IsAvailable(pref.ingredient)) continue;

            if (pref.ingredient.category != IngredientCategory.Tea)
                TryAddWeighted(extras, pref.ingredient, pref.weight);
        }

        currentOrder = new Order(tea, extras);
        hasOrder = true;
    }

    // Placeholder for the upgrades system: later this will ask the UnlockManager
    // whether the player has unlocked this ingredient yet.
    private bool IsAvailable(IngredientData ingredient)
    {
        return true;
    }

    private void TryAddWeighted(List<IngredientData> extras, IngredientData ingredient, float weight)
    {
        float chance = Mathf.Clamp01(weight * 0.35f);
        if (Random.value < chance)
            extras.Add(ingredient);
    }

    public string GetOrderDescription()
    {
        string teaText = currentOrder.tea.displayName.ToLower();
        if (currentOrder.extras.Count == 0)
            return teaText;

        string extraText = string.Join(" and ", currentOrder.extras.ConvertAll(e => e.displayName.ToLower()));
        return $"{teaText} with {extraText}";
    }

    public bool HasOrder() => hasOrder;
    public void ClearOrder() => hasOrder = false;
}