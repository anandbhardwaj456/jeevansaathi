namespace JeevanSetu.Domain.Events
{
    public sealed class CitizenRegistered : DomainEvent
    {
        public string JeevanId { get; }
        public string MobileNumber { get; }
        public string EmailAddress { get; }

        public CitizenRegistered(string jeevanId, string mobileNumber, string emailAddress)
        {
            JeevanId = jeevanId;
            MobileNumber = mobileNumber;
            EmailAddress = emailAddress;
        }
    }
}
