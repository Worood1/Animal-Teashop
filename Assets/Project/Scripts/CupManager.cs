using System.Collections.Generic;
using UnityEngine;

public class CupManager : MonoBehaviour
{
    public static CupManager Instance;

    [Header("Cup Setup")]
    public GameObject cupPrefab;
    public Transform cupSpawnPoint;

    private GameObject currentCup;
    private Transform currentFillPoint;
    private HashSet<IngredientData> currentIngredients = new HashSet<IngredientData>();
    private bool hasTea = false;
    private IngredientData pendingTeabag = null; // waiting for kettle click

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HasCup()
    {
        return currentCup != null;
    }

    public void PlaceCup()
    {
        if (currentCup != null)
        {
            Debug.Log("There's already a cup on the counter.");
            return;
        }

        AudioManager.Instance.PlayCupPlace();
        
        currentCup = Instantiate
        (
            cupPrefab,
            cupSpawnPoint.position,
            Quaternion.identity
        );
        currentFillPoint = currentCup.transform.Find("FillPoint");
        currentIngredients.Clear();
        hasTea = false;
        pendingTeabag = null;
        Debug.Log("Empty cup placed on counter.");
    }

    public void SelectTeabag(IngredientData tea)
    {
        if (currentCup == null)
        {
            Debug.Log("No cup on the counter yet!");
            return;
        }

        if (hasTea)
        {
            Debug.Log("Cup already has tea. Throw it away to start a new one.");
            return;
        }

        pendingTeabag = tea;
        Debug.Log(tea.displayName + " selected. Click the kettle to brew.");
    }

    // Called when the kettle is clicked
    public void BrewSelectedTea()
    {
        if (currentCup == null || pendingTeabag == null)
        {
            Debug.Log("No tea selected or no cup on the counter.");
            return;
        }

        if (hasTea)
        {
            Debug.Log("Cup already has tea. Throw it away to start a new one.");
            return;
        }

        SpawnVisual(pendingTeabag);
        currentIngredients.Add(pendingTeabag);
        hasTea = true;
        Debug.Log(pendingTeabag.displayName + " brewed into the cup.");
        pendingTeabag = null;
    }

    public void AddAddOn(IngredientData ingredient)
    {
        if (currentCup == null)
        {
            Debug.Log("No cup on the counter yet!");
            return;
        }

        if (!hasTea)
        {
            Debug.Log("Add tea before add-ons!");
            return;
        }

        if (currentIngredients.Contains(ingredient))
        {
            Debug.Log(ingredient.displayName + " is already in the cup.");
            return;
        }

        SpawnVisual(ingredient);
        currentIngredients.Add(ingredient);
        Debug.Log("Cup now contains: " + currentIngredients.Count + " ingredient(s).");
    }

    public void ThrowAwayCup()
    {
        if (currentCup == null) return;

        Destroy(currentCup);
        currentCup = null;
        currentFillPoint = null;
        currentIngredients.Clear();
        hasTea = false;
        pendingTeabag = null;
        Debug.Log("Cup thrown away.");
    }

    public HashSet<IngredientData> GetCurrentIngredients()
    {
        return currentIngredients;
    }

    private void SpawnVisual(IngredientData ingredient)
    {
        if (ingredient.cupVisualPrefab == null)
        {
            Debug.LogWarning("No visual prefab found for ingredient: " + ingredient.displayName);
            return;
        }
        GameObject visual = Instantiate(ingredient.cupVisualPrefab, currentFillPoint.position, Quaternion.identity, currentFillPoint);
        visual.transform.localPosition = Vector3.zero;
    }

    public bool ServeCup()
    {
        if (currentCup == null)
        {
            Debug.Log("No cup to serve!");
            return false;
        }
        if (!OrderManager.Instance.HasOrder())
        {
            Debug.Log("No active order to compare against.");
            return false;
        }

        Order order = OrderManager.Instance.currentOrder;

        bool isCorrect = IsCupCorrect();

        if (isCorrect)
        {
            AudioManager.Instance.PlayCorrect();

            int pay = 3; // base pay for tea
            foreach (IngredientData extra in order.extras)
            {
                pay += extra.bonusPay; // each extra adds its own bonus
            }

            int tip = 0;
            CustomerProfile profile = CustomerManager.Instance.CurrentProfile;
            if (Random.value < profile.tipChance)
                tip = Random.Range(profile.tipMin, profile.tipMax + 1);

            CurrencyManager.Instance.AddEarnings(pay, tip);
        }
        else
        {
            AudioManager.Instance.PlayWrong();
        }

        Debug.Log(isCorrect ? "Order correct! Animal is happy." : "Order doesn't match...");

        ThrowAwayCup();
        OrderManager.Instance.ClearOrder();

        return isCorrect;
    }

    public bool HasTeaState() => hasTea;

    public bool IsCupWrong()
    {
        if (currentCup == null || !OrderManager.Instance.HasOrder()) return false;

        Order order = OrderManager.Instance.currentOrder;

        foreach (IngredientData ingredient in currentIngredients)
        {
            if (ingredient != order.tea && !order.extras.Contains(ingredient))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsCupCorrect()
    {
        if (currentCup == null || !OrderManager.Instance.HasOrder()) return false;

        Order order = OrderManager.Instance.currentOrder;

        bool teaMatches = currentIngredients.Contains(order.tea);
        bool extrasMatch = order.extras.Count == (currentIngredients.Count - (hasTea ? 1 : 0)) && order.extras.TrueForAll(e => currentIngredients.Contains(e));

        return teaMatches && extrasMatch;
    }

    public bool HasPendingTeabag() => pendingTeabag != null;
}