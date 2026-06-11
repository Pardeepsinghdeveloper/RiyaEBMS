using FluentValidation;
using RiyaEBMS.DTO;

namespace RiyaEBMS.Repos.Validators.Entity
{
    public class UpdateEntityRequestDtoValidator : AbstractValidator<UpdateEntityRequestDto>
    {
        public UpdateEntityRequestDtoValidator()
        {
            RuleFor(x => x.EntityId)
                .GreaterThan(0)
                .WithMessage("EntityId must be greater than zero.");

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

