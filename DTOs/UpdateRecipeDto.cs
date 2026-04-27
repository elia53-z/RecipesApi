using RecipesApi.Models;

namespace RecipesApi.DTOs;

public record UpdateRecipeDto(
    string Name,
    RecipeStatus Status,
    decimal BatchSize,
    decimal Loss
);