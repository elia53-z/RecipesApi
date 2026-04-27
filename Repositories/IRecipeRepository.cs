using RecipesApi.Models;

namespace RecipesApi.Repositories;

public interface IRecipeRepository
{
    Task<IEnumerable<Recipe>> GetAllAsync(string? name, RecipeStatus? status);
    Task<Recipe?> GetByIdAsync(int id);
    Task<Recipe> CreateAsync(Recipe recipe);
    Task<Recipe?> UpdateAsync(int id, Recipe recipe);
    Task<bool> DeleteAsync(int id);
}