# Diagnostics

## Logging
- Abstraction: `Microsoft.Extensions.Logging`
- Provider: Serilog (console + rolling file)
- Correlation ID attached to operations and errors

## Log locations (planned)
- Windows: `%AppData%/Monolith/logs/`
- Linux: `~/.config/Monolith/logs/`

## Diagnostics bundle
The app will support exporting a sanitized diagnostics bundle (logs + runtime/plugin report + non-sensitive settings summary).
