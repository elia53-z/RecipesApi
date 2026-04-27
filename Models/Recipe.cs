namespace RecipesApi.Models;

public enum RecipeStatus
{
    Draft,
    Approved,
    Archived
}

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public RecipeStatus Status { get; set; }
    public decimal BatchSize { get; set; }
    public decimal Loss { get; set; }
}