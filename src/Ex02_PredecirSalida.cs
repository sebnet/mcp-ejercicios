using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Ejercicios;

// EJERCICIO 2 (predecir la salida). Programa de samples/InMemoryTransport/Program.cs (v2.4.0).
// La clave de respuesta NO se escribe a mano: este test ejecuta el escenario y guarda la salida REAL
// en outputs/ex02-actual.txt (el workflow lo sube como artefacto). Solo afirmamos lo minimo comprobable.
public class Ex02_PredecirSalida
{
    [Fact, Trait("expected", "pass")]
    public async Task Captura_salida_real()
    {
        await using var mcp = await InMemoryMcp.StartAsync(
            McpServerTool.Create((string arg) => $"Echo: {arg}", new() { Name = "Echo" }));

        var tools = await mcp.Client.ListToolsAsync();
        var lines = new List<string>();
        foreach (var t in tools) lines.Add($"Tool Name: {t.Name}");
        lines.Add("");

        var echo = tools.First(t => t.Name == "Echo");
        var result = await echo.InvokeAsync(new() { ["arg"] = "Hello World" });
        lines.Add(result?.ToString() ?? "<null>");
        lines.Add($"[tipo del resultado: {result?.GetType().FullName}]");

        Directory.CreateDirectory("outputs");
        File.WriteAllLines("outputs/ex02-actual.txt", lines);

        Assert.Contains("Tool Name: Echo", lines);
        Assert.Contains(lines, l => l.Contains("Echo: Hello World"));
    }
}
