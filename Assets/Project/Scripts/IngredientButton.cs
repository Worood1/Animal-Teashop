using UnityEngine;

public class IngredientButton : MonoBehaviour
{
    [Tooltip("Drag the ingredient asset (from the Ingredients folder) here")]
    public IngredientData ingredient;

    private void OnMouseDown()
    {
        if (ingredient == null)
        {
            Debug.LogWarning(name + " has no ingredient assigned in the Inspector!");
            return;
        }

        AudioManager.Instance.PlayClick();

        if (ingredient.category == IngredientCategory.Tea)
            CupManager.Instance.SelectTeabag(ingredient);
        else
            CupManager.Instance.AddAddOn(ingredient);
    }
}