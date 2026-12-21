using UnityEngine;

public enum IngredientCategory { Tea, AddOn, Fruit, Syrup}

[CreateAssetMenu(menuName = "TeaShop/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string displayName;
    public IngredientCategory category;
    public Sprite icon;
    public GameObject cupVisualPrefab;
    public int bonusPay = 1;
    public bool unlockedByDefault = true;
    public int unlockCost = 10; 
}
