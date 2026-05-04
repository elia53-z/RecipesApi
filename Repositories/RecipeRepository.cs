using Microsoft.EntityFrameworkCore;
using RecipesApi.Database;
using RecipesApi.Models;

namespace RecipesApi.Repositories;

public class RecipeRepository(AppDbContext db)
    : GenericRepository<Recipe, int>(db), IRecipeRepository
{
    public Task<Recipe?> GetByIdReadOnlyAsync(int id, CancellationToken ct = default)
        => Set.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);

    private static string EscapeForILikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
    }

    public async Task<IEnumerable<Recipe>> GetFilteredAsync(
        string? name,
        RecipeStatus? status,
        CancellationToken ct = default)
    {
        var query = Set.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var trimmed = name.Trim();
            if (trimmed.Length > 200)
                trimmed = trimmed[..200];

            var pattern = $"%{EscapeForILikePattern(trimmed)}%";
            query = query.Where(r => EF.Functions.ILike(r.Name, pattern));
        }

        if (status is not null)
            query = query.Where(r => r.Status == status);

        return await query.ToListAsync(ct);
    }
}
