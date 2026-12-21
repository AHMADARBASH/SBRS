---
name: Token Saver
description: Persistent project knowledge graph and project-map system that minimizes token use by reusing structural knowledge of the codebase instead of re-scanning it on every coding task.
---

# Token Saver

TokenSaver is a persistent project-memory system. Instead of re-discovering the architecture, dependencies, and file layout on every task, it maintains a structured knowledge graph and project maps that are generated once and incrementally updated. This drastically reduces token consumption for feature work, bug fixes, refactoring, and architecture analysis.

## Core data (persistent between sessions)

All data lives under `.opencode/` (never in `docs/`, never new `.md` files in the repo root — see project constraints below):

| File | Purpose |
|------|---------|
| `.opencode/skills/token-saver/graph/knowledge-graph.json` | Structured knowledge graph: nodes (files, types, methods, endpoints, entities, DI registrations, features) and edges (defines, implements, extends, exposes, invokes, uses, manages, registers, contains, fk). |
| `.opencode/skills/token-saver/graph/state.json` | File stamps (last-write + length) used for incremental change detection. |
| `.opencode/project-map/index.txt` | Human-readable entry point: layers, features, pointers to the section files. |
| `.opencode/project-map/{layer,features,flows,entities,endpoints,auth-di,di,xref}.txt` | Focused, human-readable project maps (one concern per file). |

The graph is **searchable and structured** (JSON). The `.txt` maps are **human-readable** summaries. Neither is regenerated on every request — only the affected parts are updated when files change.

## Supported operations

OpenCode skills are instruction-driven; the operations below are the workflows the agent follows. Invoke the one that matches the situation.

### Initialize — build the initial knowledge graph
Use when: the graph is missing, stale, or the project has never been analyzed.

```
pwsh -File .opencode/skills/token-saver/scripts/build-graph.ps1 -Mode full
# fallback: powershell -File .opencode/skills/token-saver/scripts/build-graph.ps1 -Mode full
```

This scans the project (skipping bin/, obj/, Migrations, node_modules, .git, docs/, .opencode/) and writes `knowledge-graph.json` + `state.json`. Run `-Mode full` for a clean rebuild; `-Mode refresh` for incremental updates.

### Map — generate or refresh a project/feature map
Use when: a new module/feature is introduced, an architectural change occurs, or existing maps are outdated.

```
pwsh -File .opencode/skills/token-saver/scripts/generate-map.ps1 -Mode refresh
# -Mode full rebuilds every map section
```

Read `.opencode/project-map/index.txt` first, then jump to only the section you need (e.g. `endpoints.txt` for API work, `entities.txt` for data work). Do not read whole directories.

### Search — find relevant components in the graph
Use when: you need to locate files, types, endpoints, repositories, or DI registrations related to a task before reading anything.

Query `knowledge-graph.json` (targeted `grep` is fine) for:
- the feature name (e.g. `Beneficiaries`),
- a type name (`BeneficiaryEntity`, `IBeneficiaryRepository`),
- an endpoint (`/api/beneficiaries`),
- a DI service (`IBeneficiaryRepository`),
- an entity (`BeneficiaryEntity`).

Follow edges from the matches to discover collaborators (handler → repository → entity; controller → endpoint → command → handler).

### Update — refresh the graph after code changes
Use after: adding, removing, renaming, or editing files during a task.

```
pwsh -File .opencode/skills/token-saver/scripts/build-graph.ps1 -Mode refresh
```

In `refresh` mode only files whose stamp (last-write + length) changed are re-parsed; nodes/edges from deleted files are removed. Do **not** rebuild the whole graph for every small change.

### Validate — check graph references against source
Use when: you suspect the graph is stale or a task touches an undocumented area. Re-run `build-graph.ps1 -Mode refresh` and confirm the changed-file count matches your expectation; if the graph lacks a component you need, treat source code as the truth and update the graph afterward with `Update`.

### Explain — describe a feature or flow using the graph
Use when: you need to understand an existing feature without reading the whole project. Walk the graph:
1. Find the feature node (`feature:Beneficiaries`) → its files.
2. Find endpoints (`type=endpoint`, controller=BeneficiariesController) → routes, verbs, auth policies.
3. Follow `invokes` → command/query → handler → `uses` repository → `manages` entity.
4. Read only the implicated files.

## Automatic activation

Load this skill (and run `Initialize` if the graph is missing) at the start of work involving:
- a new feature,
- a bug fix,
- code modification,
- refactoring,
- architecture analysis,
- understanding existing functionality.

After that, follow the task-based context retrieval workflow below for every task.

## Task-based context retrieval workflow

Follow these steps for every coding task:

### Step 1 — Understand the request
Identify the requested functionality, the affected feature/module, the architectural layers involved, potential dependencies/integrations, and whether this is a modification, new feature, bug fix, or refactoring.

### Step 2 — Search the knowledge graph
Query `knowledge-graph.json` (and the `.txt` maps) for related files, existing implementations, similar features, interfaces, dependencies, database structures, and conventions. Do **not** scan the whole project.

### Step 3 — Build a minimal context set
Read only the files necessary. Follow dependency relationships (edges) to discover additional relevant files. For a new API endpoint, inspect only:
- an existing endpoint example (controller + route + auth),
- the application handler/service,
- the domain entity,
- the repository interface + implementation,
- DTOs and validators,
- DI registration (if a new dependency is needed),
- authorization policy,
- related tests.

### Step 4 — Expand context when necessary
If the graph lacks information, inspect additional files. Never assume the graph is complete or always correct — **source code is the ultimate source of truth**.

### Step 5 — Implement the task
Follow the existing architecture, naming conventions, coding standards, and design patterns (Clean Architecture / MediatR commands/queries). Reuse existing components; do not duplicate implementations that already exist.

### Step 6 — Update project knowledge
After implementing, update only the affected parts:
- re-run `build-graph.ps1 -Mode refresh` (`Update`),
- refresh affected `.txt` map sections with `generate-map.ps1 -Mode refresh` (`Map`),
- register new files/classes/endpoints/dependencies in the graph,
- remove or update outdated references,
- record architectural decisions when relevant.

## Project conventions (SBRS)

- Clean Architecture: `SBRS.Domain` (entities, interfaces), `SBRS.Application` (MediatR commands/queries/handlers), `SBRS.Infrastructure` (EF Core, repositories, DI), `SBRS.API` (controllers).
- One file per operation: command/query + validator + handler under `SBRS.Application/Features/<Name>/Commands` or `Queries`.
- Entities: `SBRS.Domain/Entities/*Entity.cs : BaseEntity`; snake_case tables/columns; no `ToTable` in EF configurations.
- Repository interfaces: `SBRS.Domain/Interfaces/I*Repository.cs`; implementations under `SBRS.Infrastructure/Persistence/Repositories/*Repository.cs`; DI via `AddScoped<IInterface, Impl>()` in `DependencyInjection.cs`.
- Controllers: `SBRS.API/Controllers/*Controller.cs`, `[Route("api/[controller]")]`, `[HttpGet|Post|...]`, `[Authorize(Policy = Policies.X)]`, use `ISender` and `sender.Send(new XxxCommand/Query(...))`.
- API status codes follow `AGENTS.md` (201 for create, 204 for delete/deactivate, 200 for get/update, etc.).

## Project constraints (respect these)

Per `opencode.json`: never read, create, edit, or delete files under `docs/` or any `*.md` outside `AGENTS.md` and `.opencode/skills/**/SKILL.md`. Never create OpenAPI/Swagger JSON exports. Therefore project maps are kept as `.txt` files in `.opencode/project-map/` and the knowledge graph as JSON — **do not create `PROJECT_OVERVIEW.md` etc. in the repo root**. Never write `<summary>` doc comments or Swagger annotations.

## After changing files

When files are added, removed, or moved, run `Update` (`build-graph.ps1 -Mode refresh`) and `Map` (`generate-map.ps1 -Mode refresh`) before finishing. Never leave the graph stale after a change.

## Token optimization rules

1. Never read the entire project by default.
2. Never re-read documentation already represented accurately in the graph.
3. Prefer targeted `grep` over broad directory scans.
4. Read only the necessary sections of large files.
5. Reuse previously generated maps and the graph.
6. Do not duplicate information across project maps.
7. Expand context progressively as the task requires.
8. Verify important implementation details against source code.
9. Do not sacrifice correctness for token savings.
10. Do not hide uncertainty or rely on stale information — validate when in doubt.
