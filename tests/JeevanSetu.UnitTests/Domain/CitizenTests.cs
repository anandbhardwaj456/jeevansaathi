using System;
using FluentAssertions;
using JeevanSetu.Domain.Entities;
using JeevanSetu.Domain.Enums;
using Xunit;

namespace JeevanSetu.UnitTests.Domain
{
    public class CitizenTests
    {
        [Fact]
        public void Create_ValidCitizen_ShouldSucceed()
        {
            // Arrange
            var jeevanId = "JEVN-12345";
            var firstName = "John";
            var lastName = "Doe";
            var dob = new DateTime(1990, 1, 1);
            var gender = Gender.Male;
            var aadhaarHash = "hashed_aadhaar";
            var govIdHash = "hashed_govid";
            var mobile = "9999999999";
            var email = "john@example.com";

            // Act
            var citizen = new Citizen(jeevanId, firstName, lastName, dob, gender, aadhaarHash, govIdHash, mobile, email);

            // Assert
            citizen.Id.Should().NotBeEmpty();
            citizen.JeevanId.Should().Be(jeevanId);
            citizen.FirstName.Should().Be(firstName);
            citizen.LastName.Should().Be(lastName);
            citizen.DateOfBirth.Should().Be(dob);
            citizen.Gender.Should().Be(gender);
            citizen.MobileNumber.Should().Be(mobile);
            citizen.EmailAddress.Should().Be(email);
            citizen.IsActive.Should().BeTrue();
            citizen.CreatedOn.Should().BeLessThanOrEqualTo(DateTime.UtcNow);
        }

        [Fact]
        public void DomainEvent_CitizenRegistered_ShouldBePublished()
        {
            // Arrange
            var jeevanId = "JEVN-12345";

            // Act
            var citizen = new Citizen(jeevanId, "John", "Doe", new DateTime(1990, 1, 1), Gender.Male, "hash1", "hash2", "9999999999", "john@example.com");

            // Assert
            citizen.DomainEvents.Should().HaveCount(1);
            var domainEvent = citizen.DomainEvents.First();
            domainEvent.Should().BeOfType<JeevanSetu.Domain.Events.CitizenRegistered>();
        }

        [Fact]
        public void UpdateIdentity_ValidData_ShouldUpdateAndSetAudit()
        {
            // Arrange
            var citizen = new Citizen("JEVN-12345", "John", "Doe", new DateTime(1990, 1, 1), Gender.Male, "hash1", "hash2", "9999999999", "john@example.com");
            var originalUpdateTime = citizen.UpdatedOn;

            // Act
            System.Threading.Thread.Sleep(100); // Ensure time passes
            citizen.UpdateIdentity("Jane", "Smith", new DateTime(1991, 2, 2), Gender.Female, "8888888888", "jane@example.com", "user123");

            // Assert
            citizen.FirstName.Should().Be("Jane");
            citizen.LastName.Should().Be("Smith");
            citizen.MobileNumber.Should().Be("8888888888");
            citizen.UpdatedOn.Should().BeAfter(originalUpdateTime);
            citizen.UpdatedBy.Should().Be("user123");
        }

        [Fact]
        public void Deactivate_ValidCitizen_ShouldSetIsActiveFalse()
        {
            // Arrange
            var citizen = new Citizen("JEVN-12345", "John", "Doe", new DateTime(1990, 1, 1), Gender.Male, "hash1", "hash2", "9999999999", "john@example.com");

            // Act
            citizen.Deactivate();

            // Assert
            citizen.IsActive.Should().BeFalse();
        }

        [Fact]
        public void AddAddress_ValidAddress_ShouldBeAdded()
        {
            // Arrange
            var citizen = new Citizen("JEVN-12345", "John", "Doe", new DateTime(1990, 1, 1), Gender.Male, "hash1", "hash2", "9999999999", "john@example.com");
            var address = new CitizenAddress(citizen.Id, "123 Main St", "Apt 4", "Delhi", "Delhi", "110001", "India", AddressType.Residential);

            // Act
            citizen.AddAddress(address, "user123");

            // Assert
            citizen.Addresses.Should().HaveCount(1);
            citizen.Addresses.First().AddressLine1.Should().Be("123 Main St");
        }
    }
}
