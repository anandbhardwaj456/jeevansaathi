using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen;
using JeevanSetu.Shared;
using Xunit;

namespace JeevanSetu.IntegrationTests.Controllers
{
    public class CitizenControllerIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public CitizenControllerIntegrationTests(TestWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _jsonSerializerOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        [Fact]
        public async Task RegisterCitizen_ValidRequest_ShouldReturnCreatedResponse()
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

            var json = JsonSerializer.Serialize(command);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/v1/citizens", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<RegisterCitizenResponse>>(responseContent, _jsonSerializerOptions);

            apiResponse.Should().NotBeNull();
            apiResponse.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
            apiResponse.Data.JeevanId.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task RegisterCitizen_InvalidAadhaar_ShouldReturnBadRequest()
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

            var json = JsonSerializer.Serialize(command);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/v1/citizens", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
