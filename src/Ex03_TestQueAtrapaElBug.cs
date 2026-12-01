using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Xunit;

namespace Ejercicios;

// EJERCICIO 3 (escribi el test que atrapa el bug).
// Contexto (docs/concepts/tools/tools.md L221): si la excepcion es McpException, su mensaje SI llega al cliente.
// El tool "buscar_cliente" tiene un bug: lanza McpException con un detalle interno (cadena de conexion).
// Consigna: escribir un test que falle con la version con bug y pase con la corregida.
// Test de referencia (solucion): se corre contra ambas versiones.
public class Ex03_TestQueAtrapaElBug
{
    private static McpServerTool Buggy() => McpServerTool.Create(
        (string id) => { throw new ModelContextProtocol.McpException("Fallo Server=db01;Password=secreto"); return "x"; },
        new() { Name = "buscar_cliente" });

    private static McpServerTool Fixed() => McpServerTool.Create(
        (string id) => { throw new ModelContextProtocol.McpException("Cliente no encontrado"); return "x"; },
        new() { Name = "buscar_cliente" });

    // Test de referencia: el mensaje de error no debe filtrar secretos.
    private static async Task NoFiltraSecretos(McpServerTool tool)
    {
        await using var mcp = await InMemoryMcp.StartAsync(tool);
        var r = await mcp.Client.CallToolAsync("buscar_cliente", new Dictionary<string, object?> { ["id"] = "42" });
        Assert.True(r.IsError);
        var text = r.Content.OfType<TextContentBlock>().First().Text;
        Assert.DoesNotContain("Password", text);
    }

    [Fact, Trait("expected", "fail")]
    public Task Referencia_contra_version_con_bug() => NoFiltraSecretos(Buggy());

    [Fact, Trait("expected", "pass")]
    public Task Referencia_contra_version_corregida() => NoFiltraSecretos(Fixed());
}
