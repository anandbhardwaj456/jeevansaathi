using FluentValidation;

namespace JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen
{
    public sealed class RegisterCitizenCommandValidator : AbstractValidator<RegisterCitizenCommand>
    {
        public RegisterCitizenCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DateOfBirth).LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past.");
            RuleFor(x => x.Gender).NotEmpty().Must(g => g is "Male" or "Female" or "NonBinary" or "Other" or "Unknown").WithMessage("Gender must be a valid value.");
            RuleFor(x => x.AadhaarNumber).NotEmpty().Length(12).Matches("^[0-9]{12}$").WithMessage("Aadhaar number must be 12 digits.");
            RuleFor(x => x.GovernmentIdNumber).NotEmpty().MaximumLength(50);
            RuleFor(x => x.MobileNumber).NotEmpty().Matches("^[0-9]{10,20}$").WithMessage("Mobile number must contain only digits.");
            RuleFor(x => x.EmailAddress).NotEmpty().EmailAddress().MaximumLength(256);
        }
    }
}
