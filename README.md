# Monolith (codename: Obsidian)

Monolith is a cross-platform desktop **game / arcade suite** built with **.NET 10**, **C#**, and **PhotinoX.Blazor**.
It hosts multiple simple games (e.g., Snake, Tetris) as **pluggable RCL DLL plugins** that can be added or removed without changing core source code.

> **Development name:** Obsidian  
> **Release/public name:** Monolith

## Highlights

- Cross-platform desktop: Windows + Linux
- Blazor UI hosted with PhotinoX.Blazor
- Pluggable game DLLs (`game.json` manifest + `IGameModule` contract)
- Clean layered architecture (functional core, imperative shell)
- SOLID / DRY / KISS / YAGNI
- Structured error model (`Result` / `Error` / error codes) and logging/diagnostics
- NUnit unit + integration + architecture tests
- GitHub Actions: CI, manual artifact release, scheduled analysis

## Planned solution structure

- `Obsidian.slnx`
- `src/Obsidian.Contracts` - stable plugin ABI
- `src/Obsidian.Domain` - pure domain rules/primitives
- `src/Obsidian.Application` - use cases / ports / dispatcher
- `src/Obsidian.Infrastructure` - file system, plugin loading, storage, logging
- `src/Obsidian.Presentation` - shared Blazor UI (header/content/footer, themes, i18n)
- `src/Obsidian.Host` - PhotinoX.Blazor composition root
- `src/games/Obsidian.Games.Snake`
- `src/games/Obsidian.Games.Tetris`
- `src/games/Obsidian.Games.Template`
- `tests/*` - NUnit test projects

## UI / UX (MVP)

- Shell layout: **Header / Content / Footer**
- Primary theme: **Black & Purple** (`monolith-dark`) + additional themes
- Internationalization (i18n) with culture switcher (`en`, `es` starter)

## Prerequisites

- .NET 10 SDK (see `global.json`)
- Visual Studio 2026 (or compatible .NET 10 IDE)
- Linux: WebKitGTK runtime packages required by Photino (documented in diagnostics/docs)

## Build (once projects are scaffolded)

```bash
dotnet restore Obsidian.slnx
dotnet build Obsidian.slnx -c Release
dotnet test Obsidian.slnx -c Release
```

## Documentation

- [Architecture](docs/architecture.md)
- [Plugin Development](docs/plugin-development.md)
- [Error Codes](docs/error-codes.md)
- [Diagnostics](docs/diagnostics.md)
- [ADRs](docs/adr/README.md)
- [Detailed plan](docs/project-plan.md) *(optional: copy the local planning artifact into docs for sharing)*

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

MIT (see [LICENSE](LICENSE)).
