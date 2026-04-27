using RecipesApi.Models;

namespace RecipesApi.DTOs;

public record RecipeResponseDto(
    int Id,
    string Name,
    RecipeStatus Status,
    decimal BatchSize,
    decimal Loss
);