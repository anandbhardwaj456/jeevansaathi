using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Application.Common;
using JeevanSetu.Domain.Entities;
using JeevanSetu.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen
{
    public sealed class RegisterCitizenCommandHandler : IRequestHandler<RegisterCitizenCommand, Result<string>>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IJeevanIdGenerator _jeevanIdGenerator;
        private readonly ISensitiveDataProtector _sensitiveDataProtector;

        public RegisterCitizenCommandHandler(
            IApplicationDbContext dbContext,
            IJeevanIdGenerator jeevanIdGenerator,
            ISensitiveDataProtector sensitiveDataProtector)
        {
            _dbContext = dbContext;
            _jeevanIdGenerator = jeevanIdGenerator;
            _sensitiveDataProtector = sensitiveDataProtector;
        }

        public async Task<Result<string>> Handle(RegisterCitizenCommand request, CancellationToken cancellationToken)
        {
            var aadhaarHash = _sensitiveDataProtector.Hash(request.AadhaarNumber);
            var governmentIdHash = _sensitiveDataProtector.Hash(request.GovernmentIdNumber);
            var gender = Enum.TryParse<Gender>(request.Gender, true, out var parsedGender) ? parsedGender : Gender.Unknown;

            if (await _dbContext.Citizens.AnyAsync(x => x.AadhaarHash == aadhaarHash, cancellationToken))
            {
                return Result<string>.Failure("A citizen with the same Aadhaar is already registered.");
            }

            var jeevanId = _jeevanIdGenerator.Generate();
            var citizen = new Citizen(
                jeevanId,
                request.FirstName,
                request.LastName,
                request.DateOfBirth,
                gender,
                aadhaarHash,
                governmentIdHash,
                request.MobileNumber,
                request.EmailAddress);

            _dbContext.Citizens.Add(citizen);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<string>.Success(jeevanId);
        }
    }
}
