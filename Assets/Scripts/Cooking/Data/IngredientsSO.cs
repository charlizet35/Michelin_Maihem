using UnityEngine;

[CreateAssetMenu(menuName="Cooking/Ingredient")]
public class IngredientSO : ScriptableObject
{
    [Tooltip("Unique key you choose, e.g., bun_top")]
    public string id;
    public string displayName;
    public Sprite icon;
}
