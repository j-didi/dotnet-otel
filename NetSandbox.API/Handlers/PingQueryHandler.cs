using MediatR;
using Npgsql;

namespace NetSandbox.API.Handlers;

public class PingQueryHandler : IRequestHandler<PingQuery, string>
{
    private readonly IConfiguration _configuration;

    public PingQueryHandler(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public async Task<string> Handle(PingQuery request, CancellationToken cancellationToken)
    {
        var connString = _configuration.GetConnectionString("Default");

        await using var conn = new NpgsqlConnection(connString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand("SELECT 1", conn);
        var result = await cmd.ExecuteScalarAsync(cancellationToken);

        
        Console.WriteLine($"{result}");

        return "pong";
    }
}