using NutriTrack.Domain.Interfaces;
using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.Domain.Services;

/// <summary>
/// Доменная служба расчета пищевой ценности и массы готового блюда после термической обработки.
/// </summary>
public sealed class ThermalLossCalculator : IThermalLossCalculator
{
    public NutritionValues CalculateRetention(NutritionValues raw, ThermalLossProfile profile)
    {
        ArgumentNullException.ThrowIfNull(raw);
        ArgumentNullException.ThrowIfNull(profile);

        decimal fatRetention = ClampRate(1m - profile.FatDrainageRate);
        decimal retainedFat = raw.FatGrams * fatRetention;
        decimal lostFatGrams = raw.FatGrams - retainedFat;
        decimal lostCaloriesFromFat = lostFatGrams * 9m;

        decimal retainedCalories = Math.Max(0m, raw.CaloriesKcal - lostCaloriesFromFat);
        decimal retainedWater = Math.Max(0m, raw.WaterGrams * (1m - profile.WaterEvaporationRate));

        return new NutritionValues(
            caloriesKcal: retainedCalories,
            proteinGrams: raw.ProteinGrams,
            fatGrams: retainedFat,
            carbohydratesGrams: raw.CarbohydratesGrams,
            waterGrams: retainedWater);
    }

    public decimal CalculateCookedWeight(decimal rawWeightGrams, ThermalLossProfile profile)
    {
        if (rawWeightGrams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rawWeightGrams), "Масса сырого продукта должна быть больше нуля.");
        }

        ArgumentNullException.ThrowIfNull(profile);

        decimal massFactor = Math.Max(0.05m, 1m - profile.WaterEvaporationRate - profile.FatDrainageRate * 0.25m);
        return decimal.Round(rawWeightGrams * massFactor, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateYieldFactor(decimal rawWeightGrams, decimal cookedWeightGrams)
    {
        if (rawWeightGrams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rawWeightGrams), "Сырая масса должна быть строго положительной.");
        }

        if (cookedWeightGrams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cookedWeightGrams), "Масса готового блюда должна быть строго положительной.");
        }

        return decimal.Round(cookedWeightGrams / rawWeightGrams, 4, MidpointRounding.AwayFromZero);
    }

    private static decimal ClampRate(decimal rate) => Math.Clamp(rate, 0.05m, 1.00m);
}
