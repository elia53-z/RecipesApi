using RecipesApi.DTOs;
using RecipesApi.Models;

namespace RecipesApi.Services;

public interface IRecipeService
{
    Task<IEnumerable<RecipeResponseDto>> GetAllAsync(string? name, RecipeStatus? status);
    Task<RecipeResponseDto?> GetByIdAsync(int id);
    Task<RecipeResponseDto> CreateAsync(CreateRecipeDto dto);
    Task<RecipeResponseDto?> UpdateAsync(int id, UpdateRecipeDto dto);
    Task<bool> DeleteAsync(int id);
}