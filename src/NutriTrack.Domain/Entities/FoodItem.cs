using NutriTrack.Domain.Common;
using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.Domain.Entities;

/// <summary>
/// Базовый пищевой продукт из локального каталога или кэша Open Food Facts.
/// </summary>
public class FoodItem : BaseEntity
{
    public string Name { get; private set; }
    public string Barcode { get; private set; }
    public string Category { get; private set; }
    public NutritionValues NutrientsPer100g { get; private set; }

    public FoodItem(string name, string barcode, NutritionValues nutrientsPer100g, string category = "General")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Наименование продукта обязательно.", nameof(name));
        }

        ArgumentNullException.ThrowIfNull(nutrientsPer100g);

        Name = name.Trim();
        Barcode = barcode?.Trim() ?? string.Empty;
        Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim();
        NutrientsPer100g = nutrientsPer100g;
    }

    public NutritionValues CalculateForWeight(decimal grams)
    {
        if (grams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(grams), "Масса продукта должна быть больше нуля.");
        }

        return NutrientsPer100g.Scale(grams / 100m);
    }
}
