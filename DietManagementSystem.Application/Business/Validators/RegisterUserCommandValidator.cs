using DietManagementSystem.Application.Business.Commands.Auth;
using FluentValidation;

namespace DietManagementSystem.Application.Business.Validators;

public class RegisterUserCommandValidator: AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty();
    }
}