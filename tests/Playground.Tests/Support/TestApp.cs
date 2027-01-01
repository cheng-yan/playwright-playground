using Microsoft.AspNetCore.Mvc.Testing;

namespace Playground.Tests.Support;

/// <summary>Starts DemoApp once, on a free port, when the first test asks for it.</summary>
public static class TestApp
{
    private static readonly Lazy<WebApplicationFactory<Program>> Factory = new(() =>
    {
        var factory = new WebApplicationFactory<Program>();
        factory.UseKestrel(0); // A browser needs a real port, not the default in-memory server.
        factory.StartServer();
        return factory;
    });

    public static string BaseUrl => Factory.Value.ClientOptions.BaseAddress.ToString();
}
