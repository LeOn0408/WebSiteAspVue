using FluentValidation;
using webapi.Controllers;

namespace webapi.Validators;

public class AuthorizationDataValidator : AbstractValidator<AuthorizationData>
{
    public AuthorizationDataValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Логин обязателен")
            .MinimumLength(3).WithMessage("Логин должен быть не менее 3 символов");

        RuleFor(x => x.HashPass)
            .NotEmpty().WithMessage("Пароль обязателен")
            .MinimumLength(6).WithMessage("Пароль должен быть не менее 6 символов");
    }
}
