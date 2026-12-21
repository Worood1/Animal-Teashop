using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public  class IngredientPreference
{
    public IngredientData ingredient;
    [Tooltip("Higher = more likely. For teas it's a share of the pick; for extras ~1 = 35% chance. 0 = never.")]
    public float weight = 1f;
}

[CreateAssetMenu(fileName = "NewCustomer", menuName = "Teashop/Customer Profile")]
public class CustomerProfile : ScriptableObject
{
    public string customerName;
    public GameObject prefab;

    [Header("Dialogue")]
    public string arrivalLine;
    [Tooltip("Use {0} where the order description should go, e.g. 'Could I have {0}, please?'")]
    public string orderLinePrefix;
    public string correctLine;
    public string wrongLine;

    [Header("Tea and Extras Preferences (higher = more likely)")]
    public List<IngredientPreference> preferences = new List<IngredientPreference>();

    [Header("Tipping")]
    [Range(0f, 1f)] public float tipChance = 0.3f; // chance this animal tips at all
    public int tipMin = 1;
    public int tipMax = 3;
}