using MediatR;

namespace JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen
{
    public sealed class RegisterCitizenCommand : IRequest<Result<string>>
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public DateTime DateOfBirth { get; init; }
        public string Gender { get; init; } = string.Empty;
        public string AadhaarNumber { get; init; } = string.Empty;
        public string GovernmentIdNumber { get; init; } = string.Empty;
        public string MobileNumber { get; init; } = string.Empty;
        public string EmailAddress { get; init; } = string.Empty;
    }
}
