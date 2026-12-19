# Architecture

This document summarizes the Monolith (codename: Obsidian) architecture.

## Summary

- Development identity: `Obsidian.*`
- Release identity: `Monolith`
- Style: functional core, imperative shell
- Layers: Contracts -> Domain -> Application -> Infrastructure/Presentation -> Host
- Plugins: RCL DLLs discovered from `games/`, manifest-first (`game.json`)

## Detailed plan

See the full plan:
- `C:/Users/Lenovo/.opencode/plan/obsidian-monolith-architecture-plan.md`

(When this repo is shared, copy the plan into `docs/` or link a repo-local version.)
