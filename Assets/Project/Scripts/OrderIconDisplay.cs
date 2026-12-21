using UnityEngine;
using UnityEngine.UI;

public class OrderIconDisplay : MonoBehaviour
{
    [SerializeField] private Image iconPrefab;
    [SerializeField] private Transform container;

    public void Show(Order order)
    {
        Clear();
        Spawn(order.tea);

        if (order.extras == null) return;
        foreach (IngredientData extra in order.extras)
            Spawn(extra);
    }

    public void Clear()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);
    }

    private void Spawn(IngredientData ingredient)
    {
        if (ingredient == null) return;
        if (ingredient.icon == null)
        {
            Debug.LogWarning("No icon for ingredient: " + ingredient.displayName);
            return;
        }

        Image img = Instantiate(iconPrefab, container);
        img.sprite = ingredient.icon;
    }
}
