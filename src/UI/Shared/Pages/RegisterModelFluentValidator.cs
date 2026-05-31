using FluentValidation;
using FluentValidation.Results;

namespace Shared.Pages;

public class RegisterModelFluentValidator : AbstractValidator<Register.RegisterModel>
{
    public RegisterModelFluentValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Passwords do not match");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        ValidationResult result = await ValidateAsync(
            ValidationContext<Register.RegisterModel>.CreateWithOptions(
                (Register.RegisterModel)model,
                x => x.IncludeProperties(propertyName)));

        return result.IsValid
        ? Array.Empty<string>()
        : result.Errors.Select(e => e.ErrorMessage!);
    };
}
