using FluentValidation;
using RecipesApi.DTOs;

namespace RecipesApi.Validators;

public class UpdateRecipeDtoValidator : AbstractValidator<UpdateRecipeDto>
{
    public UpdateRecipeDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required");

        RuleFor(x => x.BatchSize)
            .GreaterThan(0).WithMessage("BatchSize must be greater than 0");

        RuleFor(x => x.Loss)
            .InclusiveBetween(0, 100).WithMessage("Loss must be between 0 and 100");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be Draft, Approved or Archived");
    }
}