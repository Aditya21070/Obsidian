# Error Codes

Format: `OBS-<LAYER>-<AREA>-<###>`

Layers: `CON`, `DOM`, `APP`, `INF`, `PRE`, `HST`, `PLG`

| Code | Layer | Meaning | Typical action |
|---|---|---|---|
| `OBS-INF-PLG-001` | Infrastructure | Plugin manifest missing/invalid | Fix `game.json` |
| `OBS-INF-PLG-002` | Infrastructure | Plugin assembly load failed | Check DLL/dependencies |
| `OBS-APP-NFD-001` | Application | Game not found | Refresh catalog / check plugin folder |

(Will be expanded during implementation.)
