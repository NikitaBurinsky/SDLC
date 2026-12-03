using NutriTrack.Domain.Entities;
using NutriTrack.Domain.Enums;
using NutriTrack.Domain.Interfaces;
using NutriTrack.Domain.Services;
using NutriTrack.Domain.ValueObjects;

namespace NutriTrack.UnitTests;

public class RecipeCalculationTests
{
    private readonly IThermalLossCalculator _calculator = new ThermalLossCalculator();
    private readonly Guid _demoUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public void FryingMeat_WithMeasuredShrinkage_IncreasesCalorieDensityPer100g()
    {
        // Говяжий фарш 1000 г (сырой вес) -> 750 г готового продукта после обжарки без потери жира (профиль сохранения макронутриентов)
        var mincedBeef = new FoodItem(
            "Говяжий фарш",
            "460000000001",
            new NutritionValues(caloriesKcal: 254m, proteinGrams: 17.2m, fatGrams: 20m, carbohydratesGrams: 0m, waterGrams: 61m),
            "Мясо");

        var recipe = new Recipe(_demoUserId, "Котлеты домашние", servings: 4);
        recipe.AddIngredient(mincedBeef, 1000m);

        var profile = new ThermalLossProfile(CookingMethod.Frying, 180m, 15, waterEvaporationRate: 0.25m, fatDrainageRate: 0m);
        recipe.SetThermalProfile(profile);
        recipe.SetMeasuredCookedWeight(750m);
        recipe.CalculateNutrition(_calculator);

        Assert.Equal(RecipeState.NutrientsCalculated, recipe.State);
        Assert.Equal(1000m, recipe.RawWeightGrams);
        Assert.Equal(750m, recipe.CookedWeightGrams);
        Assert.Equal(0.7500m, recipe.YieldFactor);
        // 2540 kcal / 750 g * 100 g = 338.67 kcal/100g
        Assert.Equal(338.67m, recipe.Per100gNutrients.CaloriesKcal);
        Assert.Equal(22.93m, recipe.Per100gNutrients.ProteinGrams);
    }

    [Fact]
    public void BoilingRice_WithWaterAbsorption_DecreasesCalorieDensityThreeTimes()
    {
        // Разваривание риса (ADR-0003): 200 г сухой крупы -> 600 г готовой каши
        var dryRice = new FoodItem(
            "Рис белый сухой",
            "460000000002",
            new NutritionValues(caloriesKcal: 345m, proteinGrams: 7.0m, fatGrams: 0.6m, carbohydratesGrams: 78m, waterGrams: 12m),
            "Крупы");

        var recipe = new Recipe(_demoUserId, "Рис отварной", servings: 3);
        recipe.AddIngredient(dryRice, 200m);
        recipe.SetThermalProfile(new ThermalLossProfile(CookingMethod.Boiling, 100m, 20, waterEvaporationRate: 0m, fatDrainageRate: 0m));
        recipe.SetMeasuredCookedWeight(600m);
        recipe.CalculateNutrition(_calculator);

        Assert.Equal(3.0000m, recipe.YieldFactor);
        // 690 kcal / 600 g * 100 g = 115 kcal/100g
        Assert.Equal(115.00m, recipe.Per100gNutrients.CaloriesKcal);
        Assert.Equal(26.00m, recipe.Per100gNutrients.CarbohydratesGrams);
    }

    [Fact]
    public void RawSalad_WithoutThermalCooking_PreservesTotalMassAndYieldFactorOne()
    {
        var tomato = new FoodItem("Томат свежий", "4601", new NutritionValues(20m, 1.1m, 0.2m, 3.7m, 94m), "Овощи");
        var oliveOil = new FoodItem("Масло оливковое", "4602", new NutritionValues(884m, 0m, 100m, 0m, 0m), "Масла");

        var salad = new Recipe(_demoUserId, "Салат из томатов", servings: 2);
        salad.AddIngredient(tomato, 200m);
        salad.AddIngredient(oliveOil, 10m);
        salad.SetThermalProfile(ThermalLossProfile.DefaultFor(CookingMethod.Raw));
        salad.CalculateNutrition(_calculator);
        salad.Finalize(saveToDiary: true);

        Assert.Equal(210m, salad.RawWeightGrams);
        Assert.Equal(210m, salad.CookedWeightGrams);
        Assert.Equal(1.0000m, salad.YieldFactor);
        Assert.Equal(128.40m, salad.TotalNutrients.CaloriesKcal);
        Assert.Equal(RecipeState.LoggedToDiary, salad.State);
    }

    [Fact]
    public void StateLifecycle_TransitionsRespectDomainInvariants()
    {
        var oats = new FoodItem("Овсянка", "4603", new NutritionValues(350m, 12m, 6m, 60m, 10m), "Крупы");
        var recipe = new Recipe(_demoUserId, "Овсяная каша", 1);

        Assert.Equal(RecipeState.Draft, recipe.State);
        Assert.Throws<InvalidOperationException>(() => recipe.Finalize(false));

        var ing = recipe.AddIngredient(oats, 60m);
        Assert.Equal(RecipeState.IngredientsAssembled, recipe.State);

        recipe.RemoveIngredient(ing.Id);
        Assert.Equal(RecipeState.Draft, recipe.State);
        Assert.Equal(0m, recipe.RawWeightGrams);

        recipe.AddIngredient(oats, 80m);
        recipe.SetThermalProfile(ThermalLossProfile.DefaultFor(CookingMethod.Boiling));
        Assert.Equal(RecipeState.CookingInProgress, recipe.State);

        recipe.CalculateNutrition(_calculator);
        Assert.Equal(RecipeState.NutrientsCalculated, recipe.State);

        recipe.Finalize(saveToDiary: false);
        Assert.Equal(RecipeState.SavedToCatalog, recipe.State);

        recipe.Archive();
        Assert.Equal(RecipeState.Archived, recipe.State);
        Assert.Throws<InvalidOperationException>(() => recipe.AddIngredient(oats, 10m));
    }

    [Fact]
    public void SetMeasuredCookedWeight_InvalidBounds_ThrowsArgumentOutOfRangeException()
    {
        var buckwheat = new FoodItem("Гречка", "4604", new NutritionValues(313m, 12.6m, 3.3m, 62m, 14m), "Крупы");
        var recipe = new Recipe(_demoUserId, "Гречка", 2);
        recipe.AddIngredient(buckwheat, 100m);

        Assert.Throws<ArgumentOutOfRangeException>(() => recipe.SetMeasuredCookedWeight(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => recipe.SetMeasuredCookedWeight(400m));
    }
}
