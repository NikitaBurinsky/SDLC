using NutriTrack.Domain.Common;
using NutriTrack.Domain.Enums;
using NutriTrack.Domain.Interfaces;
using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.Domain.Entities;

/// <summary>
/// Корень агрегата «Кулинарный рецепт» (Aggregate Root), управляющий жизненным циклом,
/// ингредиентами и расчётом КБЖУ с учётом термической обработки.
/// </summary>
public class Recipe : BaseEntity
{
    private readonly List<RecipeIngredient> _ingredients = [];

    public Guid UserId { get; }
    public string Title { get; private set; }
    public int Servings { get; private set; }
    public RecipeState State { get; private set; }
    public decimal RawWeightGrams { get; private set; }
    public decimal CookedWeightGrams { get; private set; }
    public ThermalLossProfile ThermalProfile { get; private set; }
    public NutritionValues TotalNutrients { get; private set; }
    public NutritionValues Per100gNutrients { get; private set; }

    public IReadOnlyCollection<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();

    public decimal YieldFactor =>
        RawWeightGrams > 0m && CookedWeightGrams > 0m
            ? decimal.Round(CookedWeightGrams / RawWeightGrams, 4, MidpointRounding.AwayFromZero)
            : 1.0000m;

    public Recipe(Guid userId, string title, int servings = 1)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор пользователя не может быть пустым.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название рецепта обязательно.", nameof(title));
        }

        if (servings <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(servings), "Количество порций должно быть не меньше 1.");
        }

        UserId = userId;
        Title = title.Trim();
        Servings = servings;
        State = RecipeState.Draft;
        ThermalProfile = ThermalLossProfile.DefaultFor(CookingMethod.Raw);
        TotalNutrients = NutritionValues.Zero();
        Per100gNutrients = NutritionValues.Zero();
    }

    public RecipeIngredient AddIngredient(FoodItem foodItem, decimal rawWeightGrams)
    {
        if (State == RecipeState.Archived)
        {
            throw new InvalidOperationException("Нельзя изменять архивированный рецепт.");
        }

        var ingredient = new RecipeIngredient(Id, foodItem, rawWeightGrams);
        _ingredients.Add(ingredient);
        RecalculateRawWeight();

        if (_ingredients.Count > 0)
        {
            State = RecipeState.IngredientsAssembled;
        }

        Touch();
        return ingredient;
    }

    public void RemoveIngredient(Guid ingredientId)
    {
        var target = _ingredients.FirstOrDefault(i => i.Id == ingredientId)
            ?? throw new KeyNotFoundException($"Ингредиент с ID {ingredientId} не найден в рецепте.");

        _ingredients.Remove(target);
        RecalculateRawWeight();
        State = _ingredients.Count > 0 ? RecipeState.IngredientsAssembled : RecipeState.Draft;
        Touch();
    }

    public void SetThermalProfile(ThermalLossProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        if (_ingredients.Count == 0)
        {
            throw new InvalidOperationException("Добавьте хотя бы один ингредиент перед выбором способа обработки.");
        }

        ThermalProfile = profile;
        State = profile.Method == CookingMethod.Raw
            ? RecipeState.IngredientsAssembled
            : RecipeState.CookingInProgress;
        Touch();
    }

    public void SetMeasuredCookedWeight(decimal cookedWeightGrams)
    {
        if (RawWeightGrams <= 0)
        {
            throw new InvalidOperationException("Сначала сформируйте сырой состав рецепта.");
        }

        if (cookedWeightGrams <= 0 || cookedWeightGrams > RawWeightGrams * 3.5m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cookedWeightGrams),
                "Некорректная итоговая масса готового блюда после термообработки.");
        }

        CookedWeightGrams = decimal.Round(cookedWeightGrams, 2, MidpointRounding.AwayFromZero);
        Touch();
    }

    public void CalculateNutrition(IThermalLossCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(calculator);

        if (_ingredients.Count == 0)
        {
            throw new InvalidOperationException("Невозможно рассчитать пищевую ценность пустого рецепта.");
        }

        if (CookedWeightGrams <= 0m)
        {
            CookedWeightGrams = ThermalProfile.Method == CookingMethod.Raw
                ? RawWeightGrams
                : calculator.CalculateCookedWeight(RawWeightGrams, ThermalProfile);
        }

        decimal yieldFactor = calculator.CalculateYieldFactor(RawWeightGrams, CookedWeightGrams);
        NutritionValues total = NutritionValues.Zero();

        foreach (RecipeIngredient ingredient in _ingredients)
        {
            NutritionValues rawPart = ingredient.FoodItem.CalculateForWeight(ingredient.RawWeightGrams);
            NutritionValues retained = calculator.CalculateRetention(rawPart, ThermalProfile);
            decimal partCookedWeight = decimal.Round(ingredient.RawWeightGrams * yieldFactor, 2, MidpointRounding.AwayFromZero);

            ingredient.UpdateRetained(partCookedWeight, retained);
            total = total.Add(retained);
        }

        TotalNutrients = total;
        Per100gNutrients = total.Scale(100m / CookedWeightGrams);
        State = RecipeState.NutrientsCalculated;
        Touch();
    }

    public void Finalize(bool saveToDiary)
    {
        if (State != RecipeState.NutrientsCalculated)
        {
            throw new InvalidOperationException("Финализация доступна только после расчёта пищевой ценности.");
        }

        State = saveToDiary ? RecipeState.LoggedToDiary : RecipeState.SavedToCatalog;
        Touch();
    }

    public void Archive()
    {
        State = RecipeState.Archived;
        Touch();
    }

    private void RecalculateRawWeight()
    {
        RawWeightGrams = decimal.Round(_ingredients.Sum(i => i.RawWeightGrams), 2, MidpointRounding.AwayFromZero);
    }
}
