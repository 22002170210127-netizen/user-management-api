using FluentValidation;
using UserManagementAPI.DTOs;

namespace UserManagementAPI.Validators;

// ─────────────────────────────────────────────────────────────────────────────
// CREATE USER VALIDATOR
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Validates the <see cref="CreateUserDto"/> payload submitted to POST /api/users.
/// All rules must pass before the request reaches the service layer.
/// </summary>
public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(150).WithMessage("Name must not exceed 150 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(255).WithMessage("Email must not exceed 255 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// UPDATE USER VALIDATOR
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Validates the <see cref="UpdateUserDto"/> payload submitted to PUT /api/users/{id}.
/// Password is optional on update but must still meet length requirements if supplied.
/// </summary>
public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(150).WithMessage("Name must not exceed 150 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(255).WithMessage("Email must not exceed 255 characters.");

        // Password is optional on update – only validate when a value is provided
        When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
        {
            RuleFor(x => x.Password)
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");
        });
    }
}
