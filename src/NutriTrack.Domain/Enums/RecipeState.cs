namespace NutriTrack.Domain.Enums;

/// <summary>
/// Дискретные состояния жизненного цикла составного кулинарного рецепта (соответствует State Machine Diagram).
/// </summary>
public enum RecipeState
{
    Draft = 0,
    IngredientsAssembled = 1,
    CookingInProgress = 2,
    NutrientsCalculated = 3,
    LoggedToDiary = 4,
    SavedToCatalog = 5,
    Archived = 6
}
