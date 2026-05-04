using RecipesApi.Models;

namespace RecipesApi.Repositories;

public interface IRecipeRepository : IGenericRepository<Recipe, int>
{
    Task<Recipe?> GetByIdReadOnlyAsync(int id, CancellationToken ct = default);

    Task<IEnumerable<Recipe>> GetFilteredAsync(
        string? name,
        RecipeStatus? status,
        CancellationToken ct = default);
}