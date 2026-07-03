using System.Threading;
using System.Threading.Tasks;
using JeevanSetu.Application.Features.Citizens.Commands.AddAddress;
using JeevanSetu.Application.Features.Citizens.Commands.AddEmergencyContact;
using JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen;
using JeevanSetu.Application.Features.Citizens.Queries.GetCitizenById;
using JeevanSetu.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JeevanSetu.Api.Controllers
{
    [ApiController]
    [Route("api/v1/citizens")]
    public sealed class CitizenController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CitizenController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RegisterCitizenResponse>>> RegisterCitizen([FromBody] RegisterCitizenCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Succeeded)
            {
                return BadRequest(ApiResponse<RegisterCitizenResponse>.FailureResponse(result.Errors, "Citizen registration failed."));
            }

            return CreatedAtAction(nameof(GetCitizen), new { jeevanId = result.Data }, ApiResponse<RegisterCitizenResponse>.SuccessResponse(new RegisterCitizenResponse { JeevanId = result.Data! }, "Citizen registered successfully."));
        }

        [HttpGet("{jeevanId}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<GetCitizenByIdResponse>>> GetCitizen(string jeevanId, CancellationToken cancellationToken)
        {
            var query = new GetCitizenByIdQuery { JeevanId = jeevanId };
            var result = await _mediator.Send(query, cancellationToken);

            if (!result.Succeeded)
            {
                return NotFound(ApiResponse<GetCitizenByIdResponse>.FailureResponse(result.Errors, "Citizen not found."));
            }

            return Ok(ApiResponse<GetCitizenByIdResponse>.SuccessResponse(result.Data!, "Citizen retrieved successfully."));
        }

        [HttpPost("{jeevanId}/addresses")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<string>>> AddAddress(string jeevanId, [FromBody] AddAddressCommand command, CancellationToken cancellationToken)
        {
            command = new AddAddressCommand
            {
                CitizenJeevanId = jeevanId,
                AddressLine1 = command.AddressLine1,
                AddressLine2 = command.AddressLine2,
                City = command.City,
                State = command.State,
                PostalCode = command.PostalCode,
                Country = command.Country,
                AddressType = command.AddressType
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Succeeded)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(result.Errors, "Failed to add address."));
            }

            return Ok(ApiResponse<string>.SuccessResponse(result.Data!, "Address added successfully."));
        }

        [HttpPost("{jeevanId}/emergency-contacts")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<string>>> AddEmergencyContact(string jeevanId, [FromBody] AddEmergencyContactCommand command, CancellationToken cancellationToken)
        {
            command = new AddEmergencyContactCommand
            {
                CitizenJeevanId = jeevanId,
                Name = command.Name,
                Relationship = command.Relationship,
                PhoneNumber = command.PhoneNumber,
                EmailAddress = command.EmailAddress
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Succeeded)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(result.Errors, "Failed to add emergency contact."));
            }

            return Ok(ApiResponse<string>.SuccessResponse(result.Data!, "Emergency contact added successfully."));
        }
    }
}
