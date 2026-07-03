using FluentValidation;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddAddress
{
    public sealed class AddAddressCommandValidator : AbstractValidator<AddAddressCommand>
    {
        public AddAddressCommandValidator()
        {
            RuleFor(x => x.CitizenJeevanId)
                .NotEmpty().WithMessage("CitizenJeevanId is required.")
                .Matches("^JEVN-").WithMessage("Invalid JeevanId format.");

            RuleFor(x => x.AddressLine1)
                .NotEmpty().WithMessage("Address line 1 is required.")
                .MaximumLength(250).WithMessage("Address line 1 must not exceed 250 characters.");

            RuleFor(x => x.AddressLine2)
                .MaximumLength(250).WithMessage("Address line 2 must not exceed 250 characters.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100).WithMessage("City must not exceed 100 characters.");

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("State is required.")
                .MaximumLength(100).WithMessage("State must not exceed 100 characters.");

            RuleFor(x => x.PostalCode)
                .NotEmpty().WithMessage("Postal code is required.")
                .MaximumLength(20).WithMessage("Postal code must not exceed 20 characters.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100).WithMessage("Country must not exceed 100 characters.");

            RuleFor(x => x.AddressType)
                .NotEmpty().WithMessage("Address type is required.")
                .Must(BeValidAddressType).WithMessage("Invalid address type.");
        }

        private bool BeValidAddressType(string addressType)
        {
            return addressType == "Residential" || addressType == "Permanent" || addressType == "Correspondence" || addressType == "Emergency";
        }
    }
}
