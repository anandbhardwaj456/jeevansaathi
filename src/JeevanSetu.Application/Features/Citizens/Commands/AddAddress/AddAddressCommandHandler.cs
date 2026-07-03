using System;
using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Application.Common;
using JeevanSetu.Domain.Entities;
using JeevanSetu.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddAddress
{
    public sealed class AddAddressCommandHandler : IRequestHandler<AddAddressCommand, Result<string>>
    {
        private readonly IApplicationDbContext _dbContext;

        public AddAddressCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<string>> Handle(AddAddressCommand request, CancellationToken cancellationToken)
        {
            var citizen = await _dbContext.Citizens
                .FirstOrDefaultAsync(x => x.JeevanId == request.CitizenJeevanId && x.IsActive, cancellationToken);

            if (citizen == null)
            {
                return Result<string>.Failure("Citizen not found.");
            }

            if (!Enum.TryParse<AddressType>(request.AddressType, out var addressType))
            {
                return Result<string>.Failure("Invalid address type.");
            }

            var address = new CitizenAddress(
                citizen.Id,
                request.AddressLine1,
                request.AddressLine2,
                request.City,
                request.State,
                request.PostalCode,
                request.Country,
                addressType);

            citizen.AddAddress(address, "system"); // TODO: Replace "system" with actual user ID from claims

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<string>.Success($"Address added successfully for citizen {request.CitizenJeevanId}");
        }
    }
}
