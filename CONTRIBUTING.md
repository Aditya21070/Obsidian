# Contributing to Obsidian (Monolith)

Thanks for contributing to **Obsidian** (release product name: **Monolith**).

## Development principles

- Clean layered architecture (dependency rule inward)
- Functional core, imperative shell
- SOLID, DRY, KISS, YAGNI
- Explicit error handling (`Result`/`Error`, no exception-driven control flow for expected cases)
- Immutable models by default

## Project naming

- Code/project/namespace: `Obsidian.*`
- Release app/artifacts/UI branding: `Monolith`

## Branching & PRs

- `main` is always releasable
- No direct pushes to `main`
- Branch names: `feature/*`, `fix/*`, `chore/*`, `docs/*`
- Open PRs with:
  - clear description
  - tests added/updated
  - docs updated when behavior/architecture changes
  - no breaking `Obsidian.Contracts` changes without versioning note

## Required checks

CI must pass before merge:
- format verification
- build (warnings as errors in CI)
- NUnit tests
- (scheduled) code analysis runs separately

## Coding standards

- .NET 10 / C#
- Nullable enabled
- XML documentation for public APIs
- File-scoped namespaces
- No hidden mutable static state
- Prefer pure functions for domain/game rules

### Regions (allowed, minimal)
Use only when helpful for navigation:
- `#region Fields`
- `#region Constructors`
- `#region Properties`
- `#region Public API`
- `#region Internal`
- `#region Private Helpers`

Do not use regions to hide oversized classes; split responsibilities instead.

## Testing

- Framework: **NUnit**
- Assertions: FluentAssertions
- Mocking: NSubstitute
- UI components: bUnit
- Architecture rules: NetArchTest

Run:
```bash
dotnet test Obsidian.slnx -c Release
