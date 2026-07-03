using System;
using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Application.Common;
using JeevanSetu.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Application.Features.Citizens.Commands.AddEmergencyContact
{
    public sealed class AddEmergencyContactCommandHandler : IRequestHandler<AddEmergencyContactCommand, Result<string>>
    {
        private readonly IApplicationDbContext _dbContext;

        public AddEmergencyContactCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<string>> Handle(AddEmergencyContactCommand request, CancellationToken cancellationToken)
        {
            var citizen = await _dbContext.Citizens
                .FirstOrDefaultAsync(x => x.JeevanId == request.CitizenJeevanId && x.IsActive, cancellationToken);

            if (citizen == null)
            {
                return Result<string>.Failure("Citizen not found.");
            }

            var emergencyContact = new EmergencyContact(
                citizen.Id,
                request.Name,
                request.Relationship,
                request.PhoneNumber,
                request.EmailAddress);

            citizen.AddEmergencyContact(emergencyContact, "system"); // TODO: Replace "system" with actual user ID from claims

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<string>.Success($"Emergency contact added successfully for citizen {request.CitizenJeevanId}");
        }
    }
}
