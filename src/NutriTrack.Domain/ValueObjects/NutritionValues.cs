namespace NutriTrack.Domain.ValueObjects;

/// <summary>
/// Неизменяемый объект-значение, представляющий профиль пищевой ценности (КБЖУ и содержание влаги).
/// </summary>
public sealed record NutritionValues
{
    public decimal CaloriesKcal { get; }
    public decimal ProteinGrams { get; }
    public decimal FatGrams { get; }
    public decimal CarbohydratesGrams { get; }
    public decimal WaterGrams { get; }

    public NutritionValues(
        decimal caloriesKcal,
        decimal proteinGrams,
        decimal fatGrams,
        decimal carbohydratesGrams,
        decimal waterGrams = 0m)
    {
        if (caloriesKcal < 0 || proteinGrams < 0 || fatGrams < 0 || carbohydratesGrams < 0 || waterGrams < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(caloriesKcal), "Показатели пищевой ценности не могут быть отрицательными.");
        }

        CaloriesKcal = decimal.Round(caloriesKcal, 2, MidpointRounding.AwayFromZero);
        ProteinGrams = decimal.Round(proteinGrams, 2, MidpointRounding.AwayFromZero);
        FatGrams = decimal.Round(fatGrams, 2, MidpointRounding.AwayFromZero);
        CarbohydratesGrams = decimal.Round(carbohydratesGrams, 2, MidpointRounding.AwayFromZero);
        WaterGrams = decimal.Round(waterGrams, 2, MidpointRounding.AwayFromZero);
    }

    public static NutritionValues Zero() => new(0m, 0m, 0m, 0m, 0m);

    public NutritionValues Add(NutritionValues other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new NutritionValues(
            CaloriesKcal + other.CaloriesKcal,
            ProteinGrams + other.ProteinGrams,
            FatGrams + other.FatGrams,
            CarbohydratesGrams + other.CarbohydratesGrams,
            WaterGrams + other.WaterGrams);
    }

    public NutritionValues Scale(decimal factor)
    {
        if (factor < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(factor), "Масштабирующий коэффициент не может быть отрицательным.");
        }

        return new NutritionValues(
            CaloriesKcal * factor,
            ProteinGrams * factor,
            FatGrams * factor,
            CarbohydratesGrams * factor,
            WaterGrams * factor);
    }
}
