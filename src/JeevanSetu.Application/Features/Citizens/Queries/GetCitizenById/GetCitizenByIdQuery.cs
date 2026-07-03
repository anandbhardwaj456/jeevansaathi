using MediatR;

namespace JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById
{
    public sealed class GetCitizenByIdQuery : IRequest<Result<GetCitizenByIdResponse>>
    {
        public string JeevanId { get; init; } = string.Empty;
    }
}
