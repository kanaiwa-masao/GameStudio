# Technical Preferences

<!-- Populated by /setup-engine. Updated as the user makes decisions throughout development. -->
<!-- All agents reference this file for project-specific standards and conventions. -->

## Engine & Language

- **Engine**: Unity 6.3 LTS
- **Language**: C#
- **Rendering**: URP (Universal Render Pipeline) — recommended for mobile
- **Physics**: Unity Physics (built-in 3D) / Physics 2D as needed

## Input & Platform

<!-- Written by /setup-engine. Read by /ux-design, /ux-review, /test-setup, /team-ui, and /dev-story -->
<!-- to scope interaction specs, test helpers, and implementation to the correct input methods. -->

- **Target Platforms**: PC (Windows / macOS)
- **Input Methods**: Keyboard + Mouse
- **Primary Input**: Keyboard + Mouse
- **Gamepad Support**: None
- **Touch Support**: None
- **Platform Notes**: Desktop-first design — WASD movement + mouse-aim shooter
  conventions. Standard 16:9 / 16:10 aspect ratios. Support windowed and
  fullscreen modes. ESC for pause/menu. No platform-store specific requirements
  during the learning phase.

## Naming Conventions

- **Classes**: PascalCase (e.g., `PlayerController`)
- **Variables**: PascalCase for public, _camelCase for private (e.g., `MoveSpeed`, `_currentHealth`)
- **Signals/Events**: PascalCase + `EventHandler` suffix or UnityEvent
- **Files**: PascalCase matching class (e.g., `PlayerController.cs`)
- **Scenes/Prefabs**: PascalCase (e.g., `MainMenu.unity`, `Player.prefab`)
- **Constants**: UPPER_SNAKE_CASE or PascalCase

## Performance Budgets

- **Target Framerate**: 60 fps (graceful degradation to 30 fps on low-end devices)
- **Frame Budget**: 16.6 ms (60 fps) / 33.3 ms (30 fps fallback)
- **Draw Calls**: < 100 per frame (mobile)
- **Memory Ceiling**: 1.5 GB (iOS / mid-range Android)

## Testing

- **Framework**: NUnit + Unity Test Framework (EditMode + PlayMode tests)
- **Minimum Coverage**: TBD (set after first sprint baseline)
- **Required Tests**: Balance formulas, gameplay systems, networking (if applicable)

## Forbidden Patterns

<!-- Add patterns that should never appear in this project's codebase -->
- [None configured yet — add as architectural decisions are made]

## Allowed Libraries / Addons

<!-- Add approved third-party dependencies here -->
- [None configured yet — add as dependencies are approved]

## Architecture Decisions Log

<!-- Quick reference linking to full ADRs in docs/architecture/ -->
- [No ADRs yet — use /architecture-decision to create one]

## Engine Specialists

<!-- Written by /setup-engine when engine is configured. -->
<!-- Read by /code-review, /architecture-decision, /architecture-review, and team skills -->
<!-- to know which specialist to spawn for engine-specific validation. -->

- **Primary**: unity-specialist
- **Language/Code Specialist**: unity-specialist (C# review — primary covers it)
- **Shader Specialist**: unity-shader-specialist (Shader Graph, HLSL, URP/HDRP materials)
- **UI Specialist**: unity-ui-specialist (UI Toolkit UXML/USS, UGUI Canvas, runtime UI)
- **Additional Specialists**: unity-dots-specialist (ECS, Jobs system, Burst compiler), unity-addressables-specialist (asset loading, memory management, content catalogs)
- **Routing Notes**: Invoke primary for architecture and general C# code review. Invoke DOTS specialist for any ECS/Jobs/Burst code. Invoke shader specialist for rendering and visual effects. Invoke UI specialist for all interface implementation. Invoke Addressables specialist for asset management systems.

### File Extension Routing

<!-- Skills use this table to select the right specialist per file type. -->
<!-- If a row says [TO BE CONFIGURED], fall back to Primary for that file type. -->

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| Game code (.cs files) | unity-specialist |
| Shader / material files (.shader, .shadergraph, .mat) | unity-shader-specialist |
| UI / screen files (.uxml, .uss, Canvas prefabs) | unity-ui-specialist |
| Scene / prefab / level files (.unity, .prefab) | unity-specialist |
| Native extension / plugin files (.dll, native plugins) | unity-specialist |
| General architecture review | unity-specialist |
