using NutriTrack.Domain.Common;
using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.Domain.Entities;

/// <summary>
/// Сущность ингредиента в составе сложного рецепта.
/// </summary>
public class RecipeIngredient : BaseEntity
{
    public Guid RecipeId { get; private set; }
    public Guid FoodItemId { get; private set; }
    public FoodItem FoodItem { get; private set; }
    public decimal RawWeightGrams { get; private set; }
    public decimal CookedWeightGrams { get; private set; }
    public NutritionValues RetainedNutrients { get; private set; }

    public RecipeIngredient(Guid recipeId, FoodItem foodItem, decimal rawWeightGrams)
    {
        ArgumentNullException.ThrowIfNull(foodItem);
        if (rawWeightGrams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rawWeightGrams), "Масса сырого ингредиента должна быть больше нуля.");
        }

        RecipeId = recipeId;
        FoodItemId = foodItem.Id;
        FoodItem = foodItem;
        RawWeightGrams = rawWeightGrams;
        CookedWeightGrams = rawWeightGrams;
        RetainedNutrients = foodItem.CalculateForWeight(rawWeightGrams);
    }

    public void UpdateRetained(decimal cookedWeight, NutritionValues nutrients)
    {
        if (cookedWeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cookedWeight), "Масса после обработки должна быть больше нуля.");
        }

        ArgumentNullException.ThrowIfNull(nutrients);

        CookedWeightGrams = cookedWeight;
        RetainedNutrients = nutrients;
        Touch();
    }
}
