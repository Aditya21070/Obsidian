# Plugin Development

## Goal
Create a game plugin for Monolith without changing core code.

## Rules
- Reference **only** `Obsidian.Contracts`.
- Provide a `game.json` manifest.
- Implement `IGameModule`.
- Keep game rules pure/deterministic where possible (functional core).
- Use `--mono-*` theme tokens and scoped CSS.

## Planned plugin shape
- `game.json`
- `<Name>GameModule.cs`
- `Models/`
- `Logic/` (pure reducer/rules)
- `Components/` (Razor UI)

See `Obsidian.Games.Template` (Milestone 8).
