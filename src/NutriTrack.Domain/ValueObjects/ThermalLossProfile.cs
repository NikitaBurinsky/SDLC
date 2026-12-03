using NutriTrack.Domain.Enums;

namespace NutriTrack.Domain.ValueObjects;

/// <summary>
/// Параметры термического режима и коэффициенты кулинарных потерь.
/// </summary>
public sealed record ThermalLossProfile
{
    public CookingMethod Method { get; }
    public decimal TemperatureC { get; }
    public int DurationMinutes { get; }
    public decimal WaterEvaporationRate { get; }
    public decimal FatDrainageRate { get; }

    public ThermalLossProfile(
        CookingMethod method,
        decimal temperatureC,
        int durationMinutes,
        decimal waterEvaporationRate,
        decimal fatDrainageRate)
    {
        if (durationMinutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Длительность обработки не может быть отрицательной.");
        }

        Method = method;
        TemperatureC = temperatureC;
        DurationMinutes = durationMinutes;
        WaterEvaporationRate = Math.Clamp(waterEvaporationRate, -2.5m, 0.95m);
        FatDrainageRate = Math.Clamp(fatDrainageRate, 0m, 0.95m);
    }

    public static ThermalLossProfile DefaultFor(CookingMethod method) => method switch
    {
        CookingMethod.Raw => new(CookingMethod.Raw, 20m, 0, 0.00m, 0.00m),
        CookingMethod.Boiling => new(CookingMethod.Boiling, 100m, 25, 0.15m, 0.05m),
        CookingMethod.Frying => new(CookingMethod.Frying, 180m, 15, 0.30m, 0.12m),
        CookingMethod.Baking => new(CookingMethod.Baking, 200m, 40, 0.25m, 0.10m),
        CookingMethod.Stewing => new(CookingMethod.Stewing, 95m, 45, 0.18m, 0.04m),
        CookingMethod.Steaming => new(CookingMethod.Steaming, 100m, 20, 0.08m, 0.02m),
        _ => throw new ArgumentOutOfRangeException(nameof(method))
    };
}
