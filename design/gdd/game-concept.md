# Game Concept: HeroShooter (working title)

*Created: 2026-05-09*
*Status: Draft — learning project*

---

## Elevator Pitch

> A third-person over-shoulder energy-bullet shooter built as a Unity 6.3 LTS
> learning project. The player controls a hero who moves around a small arena,
> aims with the mouse, and destroys breakable targets with energy projectiles.

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | Third-person shooter (learning prototype) |
| **Platform** | PC (Windows / macOS) |
| **Target Audience** | The developer themselves — first Unity project |
| **Player Count** | Single-player |
| **Session Length** | 2-5 minutes (test sessions) |
| **Monetization** | None (learning project, not for release) |
| **Estimated Scope** | Tiny (3-5 days, solo) |
| **Comparable Titles** | Genshin Impact's combat camera (visual reference only); any basic Unity third-person shooter tutorial |

---

## Core Fantasy

You are a hero with a magical energy weapon. You move through space, line up
shots, and feel the satisfying feedback of bullets connecting and targets
shattering. The fantasy is simple and pure: **point, shoot, destroy**.

For this learning project, the fantasy is intentionally minimal — the goal is
mastering the mechanics of *making* the game, not crafting a deep player
experience.

---

## Unique Hook

None intended — this is a learning project. The "hook" for the developer is
that it's their first hands-on Unity build covering a complete vertical slice
of basic 3D shooter systems.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Sensation** (sensory pleasure) | 1 | Bullet impact VFX, target destruction particles, hit-stop |
| **Challenge** | 2 | Aiming at moving-distance targets — purely mechanical skill |
| **Fantasy** | 3 | "Hero with energy weapon" — minimal but present |
| Narrative / Fellowship / Discovery / Expression / Submission | N/A | Out of scope for a learning prototype |

### Key Dynamics
Players (the dev playtesting) will naturally start trying to chain target
destructions, looking for fast aim techniques, and testing the limits of the
shooting system.

### Core Mechanics
1. **Third-person character movement** — WASD relative to camera
2. **Mouse-aimed energy bullet firing** — left-click to shoot
3. **Destructible target objects** — colliders that break on bullet hit

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Need | How This Game Satisfies It | Strength |
| ---- | ---- | ---- |
| **Autonomy** | Free movement and aiming in the arena | Supporting |
| **Competence** | "Did the bullet hit?" instant feedback loop | Core |
| **Relatedness** | None — solo learning prototype | Minimal |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers** — destroy all targets in the arena
- [ ] Explorers / Socializers / Killers — N/A for this scope

### Flow State Design

- **Onboarding**: Spawn in arena, click to shoot — self-evident from controls
- **Difficulty scaling**: None planned for MVP; targets are static or simple
- **Feedback clarity**: Hit VFX + sound; target shatters on destruction
- **Recovery from failure**: There is no "failure" in MVP — no enemies, no health

---

## Core Loop

### Moment-to-Moment (30 seconds)
Move with WASD, aim with mouse, click to fire energy bullets, watch them hit
targets and shatter them.

### Short-Term (5 minutes)
Clear an arena of all spawned targets. Reset and try again to improve speed
or aim.

### Session-Level (20-30 minutes)
Iterate as a developer — change values, tune feel, add a feature, test again.

### Long-Term Progression
None — this is a throwaway learning prototype, not a shipping game.

### Retention Hooks
None for the player. For the *developer*, the hook is the satisfaction of
each new system clicking into place (movement, then shooting, then collisions,
then VFX).

---

## Game Pillars

### Pillar 1: Learn by Touching Every Subsystem
Every core Unity subsystem the project encounters (Input System, Character
Controller / Rigidbody, Camera, Prefab instantiation, Colliders, particle/VFX,
basic audio) must be hands-on and understood, not copy-pasted blindly.

*Design test*: If we're debating a third-party asset vs. building it ourselves,
this pillar says **build it ourselves** for the MVP — use third-party only
after understanding the underlying mechanism.

### Pillar 2: Smallest Possible Vertical Slice
Every feature must justify its place by directly serving the
move/aim/shoot/destroy loop. No menus, no progression, no story.

*Design test*: If we're debating "should we add X?" and X isn't movement,
shooting, or destruction, the answer is **no** for the MVP.

### Pillar 3: Tactile Feedback Over Visual Polish
Hit feel (impact VFX, sound, hit-stop, shatter) matters more than character
modeling, animation quality, or environment art.

*Design test*: If we're choosing between "make the hero look better" and
"make the bullet hit feel better," choose **bullet hit feel**.

### Anti-Pillars (What This Game Is NOT)

- **NOT a polished shipping product** — it's a throwaway learning artifact
- **NOT a multiplayer or networked game** — out of scope, would distract from learning fundamentals
- **NOT a narrative experience** — no story, no NPCs, no dialogue
- **NOT a content-heavy game** — one arena, one weapon type, one target type for MVP

---

## Inspiration and References

| Reference | What We Take From It | What We Do Differently | Why It Matters |
| ---- | ---- | ---- | ---- |
| Generic Unity third-person tutorials | Camera follow, character controller patterns | Combine into a working firing loop | Validates the project is achievable for a beginner |
| Action-RPG combat (e.g., Genshin Impact) | Over-shoulder camera framing | Massively simplified scope | Visual reference for "diagonal-from-behind" feel |

**Non-game inspirations**: None — purely mechanical learning exercise.

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | The developer (one person) |
| **Gaming experience** | N/A (this is a developer-facing prototype) |
| **Time availability** | Multiple short sessions over 3-5 days |
| **Platform preference** | PC (development machine) |
| **Current games they play** | TBD — not relevant for prototype |
| **What they're looking for** | A complete, working Unity build covering basic 3D shooter systems |
| **What would turn them away** | Scope creep that prevents finishing |

---

## Technical Considerations

| Consideration | Assessment |
| ---- | ---- |
| **Recommended Engine** | Unity 6.3 LTS (already pinned for this project) |
| **Key Technical Challenges** | First-time integration of Input System, Character Controller, Prefab spawning, and Collider triggers |
| **Art Style** | Placeholder primitives + free Unity Asset Store assets — no custom art |
| **Art Pipeline Complexity** | Low (primitives + free assets) |
| **Audio Needs** | Minimal (one shoot SFX, one hit SFX) |
| **Networking** | None |
| **Content Volume** | One arena, ~5-10 destructible targets, one weapon |
| **Procedural Systems** | None |

---

## Risks and Open Questions

### Design Risks
- The loop may feel boring without enemies or progression — accepted, since
  the goal is learning, not retention.

### Technical Risks
- Unity 6.3 LTS post-cutoff API changes (see `docs/engine-reference/unity/VERSION.md`)
  — must reference current docs, not LLM training data.
- Input System (new) vs. legacy Input Manager — must use new Input System.

### Market Risks
- N/A (not for release).

### Scope Risks
- Tempting to add enemies, health, progression, or a menu — must resist per
  Pillar 2.

### Open Questions
- CharacterController vs. Rigidbody for movement? — decide during prototype.
- Hit-scan ray vs. spawned bullet prefab? — likely spawned prefab, since
  "watching the energy bullet travel" is part of the fantasy.

---

## MVP Definition

**Core hypothesis**: "I can build a working Unity 6.3 third-person shooting
prototype that covers movement, aiming, firing, collision, and target
destruction in 3-5 days."

**Required for MVP**:
1. Player character that moves with WASD relative to camera
2. Third-person camera that follows the player from a diagonal-rear angle
3. Mouse-aimed firing of energy bullet prefabs
4. Destructible targets that respond to bullet hits with VFX/SFX

**Explicitly NOT in MVP**:
- Enemies / AI
- Player health / damage
- Menu screens
- Multiple weapons or upgrades
- Procedural arenas
- Save / load
- Settings screen

### Scope Tiers

| Tier | Content | Features | Timeline |
| ---- | ---- | ---- | ---- |
| **MVP** | One arena, ~5 static targets | Move + aim + shoot + destroy | 3-5 days |
| **Vertical Slice** | Add moving targets, basic UI (score) | + simple HUD | +2-3 days |
| **Alpha** | Add a basic enemy, hero takes damage | + health system, game-over | +1 week |
| **Full Vision** | Out of scope — this is a learning prototype | — | — |

---

## Next Steps

- [x] Update `.claude/docs/technical-preferences.md` to PC + Keyboard/Mouse
- [ ] `/prototype HeroShooter` to begin implementation
- [ ] After prototype works: `/playtest-report` to capture lessons learned
