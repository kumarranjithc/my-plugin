# my-plugin: a C# MCP server packaged as a Claude plugin

Tools: `say_hello`, `add`, `get_current_time`, `read_config`. Resource: `config://app`.

## Install (for users)
In Claude Code:

```
/plugin marketplace add <owner>/<repo>
/plugin install my-plugin@my-mcp-plugin-marketplace
```

Windows x64 only for now. No .NET install needed (self-contained build).
The plugin runs an executable on your machine, so only install it from a source you trust.

## Develop
Requires the .NET 8 SDK.

```
dotnet build
```

Add a tool in `Program.cs`:

```csharp
[McpServerTool, Description("What this tool does, in plain words")]
public static string MyTool(string input) => "result";
```

## Package a release
Rebuild the bundled executable, bump `<Version>` in `MyMcpPlugin.csproj` and `version` in
`plugin/.claude-plugin/plugin.json`, then commit:

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o plugin/bin/win-x64
```

Layout:

```
.claude-plugin/marketplace.json   marketplace listing (repo root)
plugin/.claude-plugin/plugin.json plugin manifest
plugin/.mcp.json                  how Claude launches the server
plugin/bin/win-x64/               published executable + appsettings.json
```

For other platforms, publish with `-r osx-arm64` / `-r linux-x64` into `plugin/bin/<rid>` and
point `.mcp.json` at a launcher for the right one.

## Other AI tools
- **Gemini CLI:** add `command` pointing at the exe under `mcpServers` in `~/.gemini/settings.json`.
- **ChatGPT:** needs a remote (HTTP) MCP server. Use `ModelContextProtocol.AspNetCore` with
  `.WithHttpTransport()` and `app.MapMcp()`, hosted at a public HTTPS URL.
