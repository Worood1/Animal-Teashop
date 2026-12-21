using System.Collections.Generic;

[System.Serializable]
public struct Order
{
    public IngredientData tea;
    public List<IngredientData> extras;

    public Order(IngredientData tea, List<IngredientData> extras)
    {
        this.tea = tea;
        this.extras = extras;
    }
}