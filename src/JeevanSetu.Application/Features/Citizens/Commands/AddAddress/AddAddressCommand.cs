using System;
using MediatR;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddAddress
{
    public sealed class AddAddressCommand : IRequest<Result<string>>
    {
        public string CitizenJeevanId { get; init; } = string.Empty;
        public string AddressLine1 { get; init; } = string.Empty;
        public string? AddressLine2 { get; init; }
        public string City { get; init; } = string.Empty;
        public string State { get; init; } = string.Empty;
        public string PostalCode { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;
        public string AddressType { get; init; } = string.Empty;
    }
}
