using FluentValidation;
using JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById;

namespace JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById
{
    public sealed class GetCitizenByIdQueryValidator : AbstractValidator<GetCitizenByIdQuery>
    {
        public GetCitizenByIdQueryValidator()
        {
            RuleFor(x => x.JeevanId)
                .NotEmpty().WithMessage("JeevanId is required.")
                .Matches("^JEVN-").WithMessage("Invalid JeevanId format.");
        }
    }
}
