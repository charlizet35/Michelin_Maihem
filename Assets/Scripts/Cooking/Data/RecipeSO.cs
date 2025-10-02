using System.Collections.Generic;
using UnityEngine;

public enum RecipeCategory
{
    Burger,
    Sandwich,
    StreetFood,
    FineDining
}

[System.Serializable]
public struct IngredientReq {
    public IngredientSO ingredient;
    public int quantity;
}

[CreateAssetMenu(menuName="Cooking/Recipe")]
public class RecipeSO : ScriptableObject
{
    public string recipeName;
    public Sprite icon;                   // recipe icon
    public RecipeCategory category = RecipeCategory.Burger;
    public List<IngredientReq> requirements = new();
    public float timeLimit = 360f;         // timer
    [Range(1,5)] public int difficulty = 1;
}
