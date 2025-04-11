using DietManagementSystem.Application.Business.Commands.Auth;
using FluentValidation;

namespace DietManagementSystem.Application.Business.Validators;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}