using FluentValidation;
using RiyaEBMS.DTO;

namespace RiyaEBMS.Repos.Validators.Office
{
    public class CreateOfficeRequestDtoValidator : AbstractValidator<ERP.CreateOfficeRequestDto>
    {
        public CreateOfficeRequestDtoValidator()
        {
            RuleFor(x => x.EntityId)
                .GreaterThan(0)
                .WithMessage("EntityId must be greater than zero.");

            RuleFor(x => x.OfficeName)
                .NotEmpty()
                .WithMessage("OfficeName is required.")
                .Length(2, 200)
                .WithMessage("OfficeName must be between 2 and 200 characters.");

            RuleFor(x => x.OfficeShortName)
                .NotEmpty()
                .WithMessage("OfficeShortName is required.")
                .Length(2, 100)
                .WithMessage("OfficeShortName must be between 2 and 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}

