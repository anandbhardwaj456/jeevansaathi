using System;
using JeevanSetu.Domain.Common;

namespace JeevanSetu.Domain.Entities
{
    public sealed class CitizenAddress : BaseEntity
    {
        public Guid CitizenId { get; private set; }
        public string AddressLine1 { get; private set; }
        public string AddressLine2 { get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string PostalCode { get; private set; }
        public string Country { get; private set; }
        public AddressType AddressType { get; private set; }

        private CitizenAddress() { }

        public CitizenAddress(Guid citizenId, string addressLine1, string addressLine2, string city, string state, string postalCode, string country, AddressType addressType)
        {
            CitizenId = citizenId;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            City = city;
            State = state;
            PostalCode = postalCode;
            Country = country;
            AddressType = addressType;
        }
    }
}
