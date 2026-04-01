using MediatR;
using Microsoft.AspNetCore.Mvc;
using NetSandbox.API.Handlers;

namespace NetSandbox.API.Controllers;

[ApiController]
[Route("[controller]")]
public class PingController : ControllerBase
{
    private readonly IMediator _mediator;

    public PingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet(Name = "Ping")]
    public async Task<string> Get()
    {
        return await _mediator.Send(new PingQuery());
    }
}