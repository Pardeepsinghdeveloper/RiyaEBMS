using FluentValidation;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.Application.Validators
{
    public class CreateUpdateStaffValidator : AbstractValidator<CreateUpdateStaffMemberDto>
    {
        public CreateUpdateStaffValidator()
        {
            RuleFor(x => x.EmployeeCode).NotEmpty();
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Salary).GreaterThan(0);
            RuleFor(x => x.PhoneNumber).Matches("^\\+?[0-9]{7,15}$").WithMessage("Invalid phone number");
        }
    }
}