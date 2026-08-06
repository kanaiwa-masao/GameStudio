# HeroShooter Prototype — Setup Guide

> **PROTOTYPE — NOT FOR PRODUCTION.** Standards are intentionally relaxed.
> Quality is "does it answer the question?" not "is it shippable?"

This is a Unity 6.3 LTS learning prototype. The goal is to build a working
third-person shooter covering **move / aim / shoot / destroy** in 3–5 days.

---

## What you'll need before starting

- **Unity Hub** installed
- **Unity 6.3 LTS** Editor installed (via Hub)
- **A Unity project at this repo root** (`/Users/kaneiwamasao/projects/GameStudio`),
  created from the **3D (URP)** template

If the project isn't created yet, open Unity Hub → New Project → 3D (URP) Core →
Project Location = this repo's root → Project Name = anything (e.g. `HeroShooterUnity`).
After creation you should see `Assets/`, `ProjectSettings/`, and `Packages/` in the repo.

> Tip: keep this repo as the project root so the `prototypes/HeroShooter/` files
> are next to your Unity assets and easy to copy in.

---

## Step 1 — Install Input System package

1. `Window` → `Package Manager`
2. Top-left dropdown: `Unity Registry`
3. Find **Input System** → Install
4. Unity will ask "Enable backends?" → **Yes** (this restarts the Editor)

---

## Step 2 — Copy the prototype scripts into the project

Copy the contents of this folder's `Scripts/` into your Unity project:

```
prototypes/HeroShooter/Scripts/PlayerController.cs
prototypes/HeroShooter/Scripts/ThirdPersonCamera.cs
prototypes/HeroShooter/Scripts/PlayerShooter.cs
prototypes/HeroShooter/Scripts/EnergyBullet.cs
prototypes/HeroShooter/Scripts/DestructibleTarget.cs
```

Suggested destination inside Unity:

```
Assets/Prototypes/HeroShooter/Scripts/
```

(Unity only compiles scripts that live under `Assets/`. The files in
`prototypes/HeroShooter/Scripts/` are the source of truth — copy them into
the Assets folder. After the prototype is done you can delete both copies.)

---

## Step 3 — Create the Input Actions asset

1. In `Assets/Prototypes/HeroShooter/`, right-click → `Create` → `Input Actions`
2. Name it `PlayerControls`
3. Double-click to open the editor
4. Action Maps (left pane) → `+` → name it `Player`
5. Add two actions to the `Player` map:

   **Action: `Move`**
   - Action Type: `Value`
   - Control Type: `Vector2`
   - Add binding → `Add 2D Vector Composite`
     - Up: `<Keyboard>/w`
     - Down: `<Keyboard>/s`
     - Left: `<Keyboard>/a`
     - Right: `<Keyboard>/d`

   **Action: `Fire`**
   - Action Type: `Button`
   - Add binding → Path: `<Mouse>/leftButton`

6. Click **Save Asset** (top of the editor)
7. With the asset selected in the Project window, in the Inspector check
   **Generate C# Class** → click **Apply** (this is optional; we use
   `PlayerInput`'s "Send Messages" mode below, which doesn't need it)

---

## Step 4 — Build the scene

### 4a — Ground

1. `GameObject` → `3D Object` → `Plane` (rename: `Ground`)
2. Scale: `(5, 1, 5)` → ~50m × 50m floor

### 4b — Player

1. `GameObject` → `3D Object` → `Capsule` (rename: `Player`)
2. Position: `(0, 1, 0)`
3. Add components (Inspector → Add Component):
   - `Character Controller`
   - `Player Input` (the new Input System component)
     - Actions: drag the `PlayerControls` asset in
     - Default Map: `Player`
     - **Behavior: `Send Messages`**  ← important
   - `Player Controller` (the script we wrote)
     - Camera Transform: leave empty (auto-fills with Camera.main)
   - `Player Shooter` (the script we wrote)

4. Create an empty child of Player named `Muzzle`
   - Position: `(0, 0.5, 0.6)` (just in front of the capsule, chest height)
   - In `Player Shooter` component, drag `Muzzle` into the Muzzle slot

### 4c — Camera

1. Select `Main Camera`
2. Remove any existing follow scripts if your URP template added one
3. Add Component → `Third Person Camera` (the script we wrote)
   - Target: drag `Player` in
   - Offset: `(2.5, 4.5, -5.5)` (default — tweak after first playtest)

### 4d — Energy Bullet prefab

1. `GameObject` → `3D Object` → `Sphere` (rename: `EnergyBullet`)
2. Scale: `(0.3, 0.3, 0.3)`
3. Add Component → `Rigidbody`
   - Use Gravity: **off**
   - Interpolation: `Interpolate`
   - Collision Detection: `Continuous`
4. Add Component → `Energy Bullet` (the script we wrote)
5. (Optional) Create a glowing material:
   - Project → right-click → Create → Material → name `M_EnergyBullet`
   - Surface Inputs → Base Map: yellow/cyan
   - Emission: enabled, bright yellow/cyan
   - Drag the material onto the sphere
6. Drag the sphere from Hierarchy into `Assets/Prototypes/HeroShooter/Prefabs/`
   to make it a Prefab. **Delete the sphere from the scene.**
7. In `Player` → `Player Shooter` → drag the prefab into the **Bullet Prefab** slot

### 4e — Destructible targets

1. `GameObject` → `3D Object` → `Cube` (rename: `Target_01`)
2. Position: somewhere visible, e.g. `(5, 1, 5)`
3. Add Component → `Destructible Target`
4. Optionally: give it a red material so it's clearly a "target"
5. Duplicate (`Cmd+D`) 4–5 times, scatter around the arena

---

## Step 5 — Press Play

- WASD = move (relative to camera)
- Mouse = aim (player auto-rotates toward cursor)
- Left-click = fire energy bullet
- Hit a target → it disappears

---

## Step 6 — Add juice (optional, time-permitting)

These are **not required for MVP** but make the prototype satisfying:

- **Impact VFX**: Create a small Particle System prefab (a burst of yellow sparks).
  Drop into Energy Bullet's `Impact Vfx Prefab` slot.
- **Destroy VFX**: A bigger sparkle/explosion. Drop into Destructible Target's
  `Destroy Vfx Prefab` slot.
- **SFX**: Find any free shoot/hit sound on the Asset Store. Drop into
  the relevant `Sfx` slots.
- **Hit-stop**: Briefly pause `Time.timeScale = 0.05f` for ~0.05s on bullet hit,
  then restore. Increases impact feel dramatically.

---

## Troubleshooting

| Symptom | Likely cause |
| --- | --- |
| Nothing moves on WASD | PlayerInput Behavior isn't "Send Messages", or the asset isn't assigned, or the Player map isn't default |
| Bullet flies but doesn't collide | Bullet collider is a Trigger (must NOT be), or Rigidbody Collision Detection is "Discrete" (use Continuous) |
| Player slides forever / floats | Character Controller not attached, or `_gravity` field is 0 |
| Camera doesn't follow | Target isn't assigned on `ThirdPersonCamera` |
| Mouse aim is wildly off | Player Y position differs a lot from `_aimPlaneHeight`. Default 1m matches a player at Y=1 |
| `linearVelocity` compile error | You're on a pre-Unity 6 version. Replace `_rb.linearVelocity` with `_rb.velocity` |

---

## When you're done playtesting

Open `REPORT.md` in this folder and fill in the **Result** and **Metrics**
sections with what you observed. That's the deliverable for this prototype.

The recommendation will be one of:
- **PROCEED** — the loop works; we should build the production version.
- **PIVOT** — something fundamental needs to change before going further.
- **KILL** — this idea doesn't work; abandon it.
