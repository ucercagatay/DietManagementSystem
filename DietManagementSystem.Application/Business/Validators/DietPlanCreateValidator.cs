using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using FluentValidation;

namespace DietManagementSystem.Application.Business.Validators;

public class DietPlanCreateValidator : AbstractValidator<DietPlanCreateCommand>
{
    public DietPlanCreateValidator()
    {
        RuleFor(x => x.DietPlanCreateDto.Title)
            .NotEmpty().WithMessage("Başlık boş olamaz.")
            .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.DietPlanCreateDto.StartDate)
            .LessThan(x => x.DietPlanCreateDto.EndDate).WithMessage("Başlangıç tarihi bitiş tarihinden önce olmalıdır.");

        RuleFor(x => x.DietPlanCreateDto.InitialWeight)
            .GreaterThan(0).WithMessage("Başlangıç kilosu 0'dan büyük olmalıdır.");

        RuleFor(x => x.DietPlanCreateDto.ClientId)
            .NotEmpty().WithMessage("Client seçilmelidir.");

        RuleFor(x => x.DietPlanCreateDto.DietitianId)
            .NotEmpty().WithMessage("Diyetisyen seçilmelidir.");

        RuleFor(x => x.DietPlanCreateDto.MealIds)
            .NotEmpty().WithMessage("En az bir öğün seçilmelidir.");
    }
}