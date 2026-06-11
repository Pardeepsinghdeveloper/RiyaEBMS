using FluentValidation;
using RiyaEBMS.DTO;

namespace RiyaEBMS.Repos.Validators.Entity
{
    public class CreateEntityRequestDtoValidator : AbstractValidator<CreateEntityRequestDto>
    {
        public CreateEntityRequestDtoValidator()
        {
            RuleFor(x => x.OrganizationId)
                .GreaterThan(0)
                .WithMessage("OrganizationId must be greater than zero.");

            RuleFor(x => x.EntityName)
                .NotEmpty()
                .MaximumLength(200)
                .WithMessage("EntityName is required and cannot exceed 200 characters.");

            RuleFor(x => x.EntityShortName)
                .MaximumLength(100)
                .WithMessage("EntityShortName cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}

