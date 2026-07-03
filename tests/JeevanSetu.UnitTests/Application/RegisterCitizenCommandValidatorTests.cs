using System;
using FluentAssertions;
using FluentValidation.TestHelper;
using JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen;
using Xunit;

namespace JeevanSetu.UnitTests.Application
{
    public class RegisterCitizenCommandValidatorTests
    {
        private readonly RegisterCitizenCommandValidator _validator;

        public RegisterCitizenCommandValidatorTests()
        {
            _validator = new RegisterCitizenCommandValidator();
        }

        [Fact]
        public void Validate_ValidCommand_ShouldPass()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                AadhaarNumber = "123456789012",
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "john@example.com"
            };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_MissingFirstName_ShouldFail()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                AadhaarNumber = "123456789012",
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "john@example.com"
            };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.FirstName);
        }

        [Fact]
        public void Validate_InvalidAadhaarLength_ShouldFail()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                AadhaarNumber = "12345678901", // Only 11 digits
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "john@example.com"
            };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.AadhaarNumber);
        }

        [Fact]
        public void Validate_FutureDateOfBirth_ShouldFail()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = DateTime.UtcNow.AddDays(1),
                Gender = "Male",
                AadhaarNumber = "123456789012",
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "john@example.com"
            };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.DateOfBirth);
        }

        [Fact]
        public void Validate_InvalidEmailAddress_ShouldFail()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                AadhaarNumber = "123456789012",
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "invalid-email"
            };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.EmailAddress);
        }

        [Fact]
        public void Validate_InvalidGender_ShouldFail()
        {
            // Arrange
            var command = new RegisterCitizenCommand
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "InvalidGender",
                AadhaarNumber = "123456789012",
                GovernmentIdNumber = "ABCD1234E",
                MobileNumber = "9999999999",
                EmailAddress = "john@example.com"
            };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Gender);
        }
    }
}
