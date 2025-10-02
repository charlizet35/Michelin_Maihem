//tracks what the player is building

using System.Collections.Generic;
using UnityEngine;

public class Plate : MonoBehaviour
{
    public List<IngredientSO> contents = new();

    public bool TryAdd(IngredientSO ing, int maxItems = 10)
    {
        if (contents.Count >= maxItems) return false;
        contents.Add(ing);
        return true;
    }

    public void Clear() => contents.Clear();
}
