using System;
using System.Collections.Generic;
using JeevanSetu.Domain.Common;
using JeevanSetu.Domain.Events;

namespace JeevanSetu.Domain.Entities
{
    public sealed class Citizen : BaseEntity
    {
        private readonly List<CitizenAddress> _addresses = new();
        private readonly List<EmergencyContact> _emergencyContacts = new();

        public string JeevanId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public Gender Gender { get; private set; }
        public string AadhaarHash { get; private set; }
        public string GovernmentIdHash { get; private set; }
        public string MobileNumber { get; private set; }
        public string EmailAddress { get; private set; }
        public IReadOnlyCollection<CitizenAddress> Addresses => _addresses.AsReadOnly();
        public IReadOnlyCollection<EmergencyContact> EmergencyContacts => _emergencyContacts.AsReadOnly();

        private Citizen() { }

        public Citizen(
            string jeevanId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            Gender gender,
            string aadhaarHash,
            string governmentIdHash,
            string mobileNumber,
            string emailAddress)
        {
            JeevanId = jeevanId;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            AadhaarHash = aadhaarHash;
            GovernmentIdHash = governmentIdHash;
            MobileNumber = mobileNumber;
            EmailAddress = emailAddress;
            AddDomainEvent(new CitizenRegistered(jeevanId, mobileNumber, emailAddress));
        }

        public void UpdateIdentity(string firstName, string lastName, DateTime dateOfBirth, Gender gender, string mobileNumber, string emailAddress, string userId)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            MobileNumber = mobileNumber;
            EmailAddress = emailAddress;
            SetAudit(userId);
        }

        public void AddAddress(CitizenAddress address, string userId)
        {
            _addresses.Add(address);
            SetAudit(userId);
        }

        public void AddEmergencyContact(EmergencyContact contact, string userId)
        {
            _emergencyContacts.Add(contact);
            SetAudit(userId);
        }

        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
    }
}
