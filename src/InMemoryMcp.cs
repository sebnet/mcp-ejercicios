using System.IO.Pipelines;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
namespace Ejercicios;

/// Servidor + cliente MCP conectados por pipes en memoria (patron de samples/InMemoryTransport/Program.cs, L6-19).
public sealed class InMemoryMcp : IAsyncDisposable
{
    public McpServer Server { get; }
    public McpClient Client { get; }

    private InMemoryMcp(McpServer server, McpClient client) { Server = server; Client = client; }

    public static async Task<InMemoryMcp> StartAsync(params McpServerTool[] tools)
    {
        Pipe clientToServer = new(), serverToClient = new();
        McpServer server = McpServer.Create(
            new StreamServerTransport(clientToServer.Reader.AsStream(), serverToClient.Writer.AsStream()),
            new McpServerOptions { ToolCollection = [.. tools] });
        _ = server.RunAsync();
        McpClient client = await McpClient.CreateAsync(
            new StreamClientTransport(clientToServer.Writer.AsStream(), serverToClient.Reader.AsStream()));
        return new InMemoryMcp(server, client);
    }

    public async ValueTask DisposeAsync()
    {
        await Client.DisposeAsync();
        await Server.DisposeAsync();
    }
}
