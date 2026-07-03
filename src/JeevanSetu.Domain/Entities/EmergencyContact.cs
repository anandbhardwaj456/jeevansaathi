using JeevanSetu.Domain.Common;

namespace JeevanSetu.Domain.Entities
{
    public sealed class EmergencyContact : BaseEntity
    {
        public string Name { get; private set; }
        public string Relationship { get; private set; }
        public string PhoneNumber { get; private set; }
        public string EmailAddress { get; private set; }

        private EmergencyContact() { }

        public EmergencyContact(string name, string relationship, string phoneNumber, string emailAddress)
        {
            Name = name;
            Relationship = relationship;
            PhoneNumber = phoneNumber;
            EmailAddress = emailAddress;
        }
    }
}
