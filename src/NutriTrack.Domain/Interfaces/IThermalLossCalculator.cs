using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.Domain.Interfaces;

/// <summary>
/// Контракт доменного сервиса расчета кулинарных изменений массы и удержания нутриентов при термообработке.
/// </summary>
public interface IThermalLossCalculator
{
    NutritionValues CalculateRetention(NutritionValues raw, ThermalLossProfile profile);
    decimal CalculateCookedWeight(decimal rawWeightGrams, ThermalLossProfile profile);
    decimal CalculateYieldFactor(decimal rawWeightGrams, decimal cookedWeightGrams);
}
