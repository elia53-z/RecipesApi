using Microsoft.EntityFrameworkCore;
using RecipesApi.Database;
using RecipesApi.Models;

namespace RecipesApi.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly AppDbContext _db;

    public RecipeRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Recipe>> GetAllAsync(string? name, RecipeStatus? status)
    {
        var query = _db.Recipes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(name))
            query = query.Where(r => EF.Functions.ILike(r.Name, $"%{name}%"));
        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        return await query.ToListAsync();
    }

    public async Task<Recipe?> GetByIdAsync(int id)
    {
        return await _db.Recipes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Recipe> CreateAsync(Recipe recipe)
    {
        _db.Recipes.Add(recipe);
        await _db.SaveChangesAsync();
        return recipe;
    }

    public async Task<Recipe?> UpdateAsync(int id, Recipe recipe)
    {
        var existing = await _db.Recipes.FindAsync(id);
        if (existing is null) return null;

        existing.Name = recipe.Name;
        existing.Status = recipe.Status;
        existing.BatchSize = recipe.BatchSize;
        existing.Loss = recipe.Loss;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Recipes.FindAsync(id);
        if (existing is null) return false;

        _db.Recipes.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}