using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById
{
    public sealed class GetCitizenByIdQueryHandler : IRequestHandler<GetCitizenByIdQuery, Result<GetCitizenByIdResponse>>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetCitizenByIdQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<GetCitizenByIdResponse>> Handle(GetCitizenByIdQuery request, CancellationToken cancellationToken)
        {
            var citizen = await _dbContext.Citizens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.JeevanId == request.JeevanId && x.IsActive, cancellationToken);

            if (citizen == null)
            {
                return Result<GetCitizenByIdResponse>.Failure("Citizen not found.");
            }

            var response = new GetCitizenByIdResponse
            {
                JeevanId = citizen.JeevanId,
                FirstName = citizen.FirstName,
                LastName = citizen.LastName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender.ToString(),
                MobileNumber = citizen.MobileNumber,
                EmailAddress = citizen.EmailAddress,
                IsActive = citizen.IsActive
            };

            return Result<GetCitizenByIdResponse>.Success(response);
        }
    }
}
