using RecipesApi.DTOs;
using RecipesApi.Models;
using RecipesApi.Repositories;

namespace RecipesApi.Services;

public class RecipeService : IRecipeService
{
    private readonly IRecipeRepository _repository;

    public RecipeService(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RecipeResponseDto>> GetAllAsync(string? name, RecipeStatus? status)
    {
        var recipes = await _repository.GetAllAsync(name, status);
        return recipes.Select(ToDto);
    }

    public async Task<RecipeResponseDto?> GetByIdAsync(int id)
    {
        var recipe = await _repository.GetByIdAsync(id);
        return recipe is null ? null : ToDto(recipe);
    }

    public async Task<RecipeResponseDto> CreateAsync(CreateRecipeDto dto)
    {
        var recipe = new Recipe
        {
            Name = dto.Name,
            Status = dto.Status,
            BatchSize = dto.BatchSize,
            Loss = dto.Loss
        };

        var created = await _repository.CreateAsync(recipe);
        return ToDto(created);
    }

    public async Task<RecipeResponseDto?> UpdateAsync(int id, UpdateRecipeDto dto)
    {
        var recipe = new Recipe
        {
            Name = dto.Name,
            Status = dto.Status,
            BatchSize = dto.BatchSize,
            Loss = dto.Loss
        };

        var updated = await _repository.UpdateAsync(id, recipe);
        return updated is null ? null : ToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static RecipeResponseDto ToDto(Recipe recipe) => new(
        recipe.Id,
        recipe.Name,
        recipe.Status,
        recipe.BatchSize,
        recipe.Loss
    );
}