using DietManagementSystem.Application.Business.Commands;
using FluentValidation;

namespace DietManagementSystem.Application.Business.Validators;

public class MealCreateCommandValidator : AbstractValidator<MealCreateCommand>
{
    public MealCreateCommandValidator()
    {
        RuleFor(x => x.Meal.Title)
            .NotEmpty().WithMessage("Başlık boş olamaz.")
            .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Meal.Description)
            .NotEmpty().WithMessage("Açıklama boş olamaz.")
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

        RuleFor(x => x.Meal.StartTime)
            .LessThan(x => x.Meal.EndTime).WithMessage("Başlangıç saati, bitiş saatinden önce olmalıdır.");
        
    }
}