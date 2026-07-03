namespace JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById
{
    public sealed class GetCitizenByIdResponse
    {
        public string JeevanId { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public DateTime DateOfBirth { get; init; }
        public string Gender { get; init; } = string.Empty;
        public string MobileNumber { get; init; } = string.Empty;
        public string EmailAddress { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
