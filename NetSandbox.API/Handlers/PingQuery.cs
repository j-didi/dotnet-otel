using MediatR;

namespace NetSandbox.API.Handlers;

public record PingQuery() : IRequest<string>;