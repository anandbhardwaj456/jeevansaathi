using MediatR;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddEmergencyContact
{
    public sealed class AddEmergencyContactCommand : IRequest<Result<string>>
    {
        public string CitizenJeevanId { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Relationship { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string? EmailAddress { get; init; }
    }
}
