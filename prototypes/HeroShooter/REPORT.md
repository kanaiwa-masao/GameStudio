## Prototype Report: HeroShooter

*Drafted: 2026-05-10*
*Playtest completed: 2026-05-13*
*Status: **CONCLUDED** — see Recommendation below.*

### Hypothesis

A first-time Unity developer can build a working third-person shooter prototype
in **3–5 days** using Unity 6.3 LTS, covering all four core verbs:
**move (WASD, camera-relative), aim (mouse), shoot (energy bullets), destroy (breakable targets)**.

The prototype is intentionally minimal — no enemies, no health, no menus, no
content beyond a single arena with placeholder primitives. The goal is to
exercise every required Unity subsystem (Input System, CharacterController,
camera follow, Prefab instantiation, Rigidbody/Collider, Particle/Audio) at
a hands-on, beginner-comprehensible level.

### Approach

Five C# scripts (`PlayerController`, `ThirdPersonCamera`, `PlayerShooter`,
`EnergyBullet`, `DestructibleTarget`) plus a `PlayerControls` Input Actions
asset and a step-by-step `README.md` for scene assembly.

Shortcuts taken (acceptable for prototype):
- All values hardcoded as `[SerializeField]` defaults — no ScriptableObject configs
- No object pooling (bullets `Instantiate`/`Destroy` directly)
- No state machine for the player — direct input-to-motion translation
- Placeholder primitives (Capsule, Sphere, Cube) — no custom 3D art
- No tests — observation-only validation
- No tuning UI — values changed by editing inspector fields

Production code separation: nothing in this prototype is intended for reuse.
A production rewrite would start fresh with proper architecture (DI, ECS or
clean MonoBehaviour, ScriptableObject configs, pooled bullets, animation
controller, etc.).

### Result

プロトタイプは Unity 6.3 LTS 上で move/aim/shoot/destroy の4動詞を全て動作させることに成功。

動作確認:
- **移動**: WASD カメラ基準移動、`moveSpeed=6` で機能。やや遅い感触。
- **カメラ**: 固定オフセット `(2.5, 4.5, -5.5)` で安定追従、揺れや見切れなし。
- **照準**: マウス座標を地面平面へ投影してPlayer回転、機能はしているが
  プレイ中マウスをほぼ動かさずに済むため照準機構への能動的関与が薄かった。
- **発射**: 0.15秒クールダウンの連射が成立、弾の視認性良好。
- **当たり判定**: 近距離・遠距離どちらも確実にヒット、すり抜けなし。
- **破壊**: 即時消滅は機能するが、VFX/SFX未設定のため達成感は限定的。

統合中に発見・解消した問題:
1. 旧セッション由来の `Assets/Settings/PlayerController.cs` が `Input.mousePosition`
   を使用しており、Active Input Handling=Input System Package で例外発生。
   コンポーネント差し替えと該当ファイル削除で解消。
2. 弾が Player の Capsule Collider 内側にスポーンし即自壊。
   Player の Capsule Collider 削除（Character Controllerで代替）と
   Muzzle Z位置を 0.6→1.2 に移動して解消。

### Metrics

- **Time to first working build**: 約5日（2026-05-08〜2026-05-13、短時間セッションを複数回）
- **Frame time at MVP scene complexity**: 計測せず（軽量シーンのため不要と判断）
- **Iteration count to reach satisfying feel**: 1（初回プレイテスト時点で本レポート締め）
- **Subjective feel rating** (1–5): movement 3 / aim 2 / fire 2 / destroy 3
- **Bugs encountered and fixed**: 2件（Result セクション参照）

### Recommendation: **PROCEED**

仮説「Unity 6.3 LTS で初学者が 3-5 日で TPS の基本4動詞を実装できるか」は
**検証成功**。4動詞すべて動作した。

主観評価が 2-3/5 に留まったのは、optional 扱いの juice 要素（impact VFX、
hit SFX、hit-stop、破壊パーティクル）を一切設定しなかったことが主因で、
学習プロトタイプの仕様通り。次の学習ステップとして自然な投資先。

照準 2/5 はマウス照準TPSのパラダイムそのものへの違和感を示唆しており、
次プロトタイプでは「進行方向追従型カメラ + 自動照準/ロックオン」など
別パラダイムの検証が候補。

### If Proceeding

For a production-quality version of this loop, expect to add:
- **Architecture**: ScriptableObject-based weapon/bullet configs; pooled bullets;
  state machine for player (idle / moving / firing / hit-react); event bus for
  loose coupling between systems.
- **Performance targets**: 60 fps on target hardware with at least 50 active
  bullets and 100 destructible targets.
- **Scope adjustments from the original concept**: introduce simple enemies
  (the next learning step) before going beyond.
- **Estimated production effort**: 1–2 weeks for a polished single-arena
  vertical slice with one enemy type, score, and basic juice.

### If Pivoting

> **TO BE FILLED IN if the playtest reveals a fundamental issue.**
>
> Examples of pivot directions if move/aim/shoot/destroy doesn't feel right:
> - Switch from CharacterController to Rigidbody if movement feels stiff
> - Switch from spawned bullet Prefab to hit-scan ray if bullets feel laggy
>   (would change the "watch the projectile travel" core fantasy — significant)
> - Switch camera from fixed-offset follow to Cinemachine if framing is hard

### If Killing

> **TO BE FILLED IN if the playtest reveals the concept is unworkable.**
>
> For a learning prototype with no commercial stakes, KILL is unlikely — but
> would apply if Unity itself blocks the developer (license issues, hardware
> incompatibility, Editor instability) and the path forward requires a
> different engine entirely.

### Lessons Learned

- 新 Input System を使うプロジェクトでは、Active Input Handling を
  「Input System Package (New)」に切り替える前に、レガシー
  `UnityEngine.Input.*` を参照しているスクリプトが Assets 配下に
  紛れていないか確認が必要。
- Character Controller を追加した Capsule には標準の Capsule Collider が
  二重に付いている。Character Controller 自体がコライダー役を兼ねるため
  標準の Capsule Collider は削除する。
- 弾プレハブは Player の衝突ボリュームの外側でスポーンさせること。
  Capsule（半径0.5）に対して Muzzle Z=0.6 は弾サイズ(半径0.15)分めり込み、
  自壊の原因になる。Z=1.0 以上を推奨。
- マウス照準を水平面へ投影する方式は技術的に成立するが、プレイヤーが
  能動的にマウスを動かす動機（reticle 表示、レーザーライン、敵が動く等）
  がないと存在感が薄い。
- `Assets/Settings/` はテンプレ既定で Render Pipeline 設定が入る場所。
  自作スクリプトはここに置かず、`Assets/Prototypes/[Name]/Scripts/` に
  namespace 付きで配置すること。
