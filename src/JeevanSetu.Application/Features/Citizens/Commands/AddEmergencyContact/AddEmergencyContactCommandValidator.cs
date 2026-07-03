using FluentValidation;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddEmergencyContact
{
    public sealed class AddEmergencyContactCommandValidator : AbstractValidator<AddEmergencyContactCommand>
    {
        public AddEmergencyContactCommandValidator()
        {
            RuleFor(x => x.CitizenJeevanId)
                .NotEmpty().WithMessage("CitizenJeevanId is required.")
                .Matches("^JEVN-").WithMessage("Invalid JeevanId format.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(150).WithMessage("Name must not exceed 150 characters.");

            RuleFor(x => x.Relationship)
                .NotEmpty().WithMessage("Relationship is required.")
                .MaximumLength(100).WithMessage("Relationship must not exceed 100 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches("^[0-9]{10,20}$").WithMessage("Phone number must be between 10 and 20 digits.");

            RuleFor(x => x.EmailAddress)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.EmailAddress))
                .WithMessage("Invalid email address format.")
                .MaximumLength(256).WithMessage("Email must not exceed 256 characters.");
        }
    }
}
