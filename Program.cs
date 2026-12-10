using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// MCP over stdio uses stdout for messages, so send all logs to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()   // the AI app starts this program and talks to it over stdin/stdout
    .WithToolsFromAssembly().WithPromptsFromAssembly()
    .WithResourcesFromAssembly();     // picks up every class marked [McpServerToolType]

await builder.Build().RunAsync();

// ---------------------------------------------------------------
// Your tools. Each public static method marked [McpServerTool]
// becomes something the AI can call. The [Description] text is
// what the AI reads to decide when to use it, so make it clear.
// ---------------------------------------------------------------
[McpServerToolType]
public static class MyTools
{
    [McpServerTool, Description("Says hello to a person by name.")]
    public static string SayHello(
        [Description("The person's name")] string name)
        => $"Hello, {name}! This came from your C# plugin.";

    [McpServerTool, Description("Adds two numbers and returns the result.")]
    public static double Add(
        [Description("First number")] double a,
        [Description("Second number")] double b)
        => a + b;

    [McpServerTool, Description("Returns the current date and time on this computer.")]
    public static string GetCurrentTime()
        => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    [McpServerResource(UriTemplate = "config://app", Name = "App config",
                       MimeType = "application/json")]
    public static string AppConfig() => ReadConfig();

    // Same data as a tool, so Claude can call it directly.
    [McpServerTool, Description("Reads the plugin's appsettings.json and returns its contents.")]
    public static string ReadConfig()
    {
        // Resolve next to the executable, not the caller's working directory.
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        return File.Exists(path) ? File.ReadAllText(path) : $"appsettings.json not found at {path}";
    }
}
