using FluentValidation;
using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Validators;

public class CreateMaintenanceKindRequestValidator : AbstractValidator<CreateMaintenanceKindRequest>
{
    public CreateMaintenanceKindRequestValidator()
    {
        RuleFor(x => x.Code).IsInEnum();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IntervalHours).GreaterThanOrEqualTo(0);
        RuleFor(x => x.EstimatedLaborHours).GreaterThan(0);
        RuleFor(x => x.RequiredCrewSize).GreaterThan(0);
    }
}
