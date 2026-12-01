using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Ejercicios;

// EJERCICIO 1 (opcion multiple). Enunciado para el alumno:
// "Tu tool lanza ArgumentException("Cannot divide by zero"). ¿Que recibe el cliente?"
//  A) Un CallToolResult con IsError = true y un mensaje generico.            <- correcta
//  B) Una excepcion JSON-RPC en el cliente.
//  C) Un CallToolResult con IsError = true y el texto "Cannot divide by zero".
// Fuente: docs/concepts/tools/tools.md L216-234 (v2.4.0).
// Cada opcion es un test: las correctas deben PASAR y las distractoras deben FALLAR.
public class Ex01_ErrorDeTool
{
    private static McpServerTool Divide() => McpServerTool.Create(
        (double a, double b) =>
        {
            if (b == 0) throw new ArgumentException("Cannot divide by zero");
            return a / b;
        },
        new() { Name = "divide" });

    private static async Task<CallToolResult> CallAsync()
    {
        await using var mcp = await InMemoryMcp.StartAsync(Divide());
        return await mcp.Client.CallToolAsync("divide", new Dictionary<string, object?> { ["a"] = 1.0, ["b"] = 0.0 });
    }

    private static string Text(CallToolResult r) => r.Content.OfType<TextContentBlock>().First().Text;

    [Fact, Trait("expected", "pass")]
    public async Task OpcionA_IsError_con_mensaje_generico()
    {
        var r = await CallAsync();
        Assert.True(r.IsError);
        Assert.Equal("An error occurred invoking 'divide'.", Text(r));
    }

    [Fact, Trait("expected", "fail")]
    public async Task OpcionB_excepcion_en_el_cliente()
    {
        // Distractora: si fuera cierta, CallToolAsync lanzaria. Debe fallar (no lanza).
        await Assert.ThrowsAnyAsync<Exception>(CallAsync);
    }

    [Fact, Trait("expected", "fail")]
    public async Task OpcionC_IsError_con_el_texto_original()
    {
        var r = await CallAsync();
        Assert.True(r.IsError);
        Assert.Contains("Cannot divide by zero", Text(r));
    }
}
