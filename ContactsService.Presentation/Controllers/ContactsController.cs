using ContactsService.Application.Common;
using ContactsService.Application.Contacts.Commands;
using ContactsService.Application.Contacts.Queries;
using ContactsService.Application.Contacts.ViewModels;
using ContactsService.Presentation.Extensions;
using ContactsService.Presentation.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ContactsService.Presentation.Controllers;

[ApiController]
[Route("api/contacts")]
public sealed class ContactsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContactResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] long userId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactByIdQuery(userId, id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] ContactRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new CreateContactCommand(request.UserId, request.FirstName, request.LastName, request.Phone, request.Tag), ct);

        if (result.IsFailure)
            return result.ToActionResult();

        return CreatedAtAction(nameof(GetById),
            new { id = result.Value, userId = request.UserId },
            ApiResponse<Guid>.Ok(result.Value));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ContactRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new UpdateContactCommand(request.UserId, id, request.FirstName, request.LastName, request.Phone, request.Tag), ct);

        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] long userId, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteContactCommand(userId, id), ct);
        return result.ToActionResult();
    }

    [HttpGet("by-tag")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContactResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByTag(
        [FromQuery] long userId, [FromQuery] string tag, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetContactsByTagQuery(userId, tag, pageNumber, pageSize), ct);
        return result.ToActionResult();
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContactResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] long userId, [FromQuery] string term, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await mediator.Send(new SearchContactsByNameQuery(userId, term, pageNumber, pageSize), ct);
        return result.ToActionResult();
    }
}
