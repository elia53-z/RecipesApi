using RecipesApi.Models;

namespace RecipesApi.DTOs;

public record CreateRecipeDto(
    string Name,
    RecipeStatus Status,
    decimal BatchSize,
    decimal Loss
);