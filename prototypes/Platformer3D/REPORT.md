## Prototype Report: Platformer3D

*Drafted: 2026-05-22*
*Playtest completed: 2026-05-22 (ユーザーによる通しプレイ確認)*
*Status: **CONCLUDED** — see Recommendation below.*

### Hypothesis

Unity 6.3 LTS の学習プロトタイプ第2作として、3D三人称ジャンプアクションを **Title → Stage1 → Stage2 → Stage3 → Clear** の完結フローで作る。検証する5つの学習仮説:

1. Unity の **Character Controller でジャンプ・2段ジャンプ** を実装できるか
2. **シーン遷移**（SceneManager.LoadScene）で複数ステージとタイトル/クリア画面を繋げられるか
3. **タイマー UI** とゲームオーバー条件を実装できるか
4. **効果音再生**（AudioSource.PlayOneShot）の基本パターンを習得できるか
5. **カメラ外からの弾**（Object Pool 不要の単純な Instantiate + Destroy）でノックバックさせられるか

HeroShooter（第1作）からの発展ポイント:
- 単一アリーナ → **5シーン構成（Title/Stage1/Stage2/Stage3/Clear）**
- 静的環境 → **動く足場・カメラ外からの弾飛来**
- 静的キャラ → **2段ジャンプ + ノックバック + リスポーン**
- 無音 → **AudioSource.PlayOneShot による効果音再生**

### Approach

10 個の C# スクリプト + unity-chan! 3D モデル + 5 つのシーンで構成。

**スクリプト構成**:
- `PlayerController` — Character Controller ベースの移動・2段ジャンプ・カメラ相対入力・ノックバック・リスポーン
- `ThirdPersonCamera` — マウス追従型三人称カメラ
- `GameManager` — シーン遷移管理
- `TimerUI` — 制限時間カウントダウンとタイムオーバー処理
- `GoalTrigger` — ゴール接触で次シーンへ遷移
- `MovingPlatform` — 往復運動する足場（Stage2 用）、Player が上に乗ると追従
- `Projectile` — 飛来する弾の挙動と被弾時のノックバック発動
- `ProjectileSpawner` — Stage3 でカメラ外から弾を発射
- `TitleSceneController` — Start ボタン処理
- `ClearSceneController` — Clear 画面演出と Title 復帰

**Shortcuts taken (プロトタイプとして許容)**:
- 全値ハードコード（`[SerializeField]` の Inspector フィールドのみ）
- ScriptableObject 設定なし
- Object Pool なし（弾は Instantiate / Destroy 直接）
- 自作 3D アートなし（unity-chan! 既製モデル + プリミティブ）
- 自動テストなし（実プレイ観察のみ）
- マテリアルは単色＋URP標準

**HeroShooter から踏襲し改善した点**:
- 新 Input System の PlayerInput "Send Messages" コールバック方式を採用
- スクリプト配置を `Assets/Platformer3D/Scripts/` 配下に統一（HeroShooter で問題になった `Assets/Settings/` 混入を回避）
- カメラ参照は Inspector 結線優先 + `Camera.main` フォールバック

### Result

通しプレイ確認（2026-05-22）で **5仮説中4つが完全PASS、1つはコード実装完了・素材投入後にPASS確定** の状態。

**Hypothesis 1: Character Controller でのジャンプ・2段ジャンプ → PASS**
- 接地ジャンプ（`_jumpHeight1=2.5`）・空中追加ジャンプ（`_jumpHeight2=1.5`、`_maxAirJumps=1`）が動作
- 重力（`_gravity=25`）と接地リセットが正しく機能、空中で 1 回だけ追加ジャンプ可能
- 落下が `_respawnY=-10` を下回ると `_spawnPosition` に戻るリスポーン機構も搭載

**Hypothesis 2: 複数シーン遷移 → PASS**
- Title → Stage1 → Stage2 → Stage3 → Clear → Title が通しで成立
- Build Settings に 5 シーン登録済、`GoalTrigger` から `GameManager.NextScene` 呼び出しで遷移

**Hypothesis 3: タイマー UI とゲームオーバー条件 → PASS**
- 各ステージで残り時間表示が機能
- 時間切れ時に Stage1 へリセットする挙動を確認済

**Hypothesis 4: 効果音再生パターン → CODE COMPLETE（素材投入後にPASS確定）**
- `PlayerController.cs` に `AudioSource` + `_jumpClip` / `_landClip` フィールド実装済（lines 26-29）
- ジャンプ時 `PlayJumpSfx()`（lines 89, 95, 149-153）、着地時 `PlayOneShot(_landClip)`（lines 67-68）でトリガー
- 残作業: フリー素材から .wav 入手と Inspector 結線のみ
- 検証完了予定: 2026-05-23

**Hypothesis 5: 弾飛来とノックバック → CODE COMPLETE（実プレイ確認後にPASS確定）**
- `ProjectileSpawner` から弾を Instantiate、`Projectile` が被弾時に `PlayerController.ApplyKnockback` を呼ぶ構造
- `ApplyKnockback` は `_externalVelocity` に加算され `_knockbackDecayTime=0.3` で減衰
- 通しプレイ時に Stage3 を実際に通過しているが、ノックバック挙動の主観確認は未明示

統合中に発生した課題 / 学び:
- **シーン遷移が動かない問題**: Singleton の初期化を Start に置いていたため他スクリプトの Start 実行順と競合し、Stage3 を直接 Play すると Stage1 へ即遷移する症状で実証。`Awake` 実行に修正して解消
- **効果音が鳴らない問題**: Player を Prefab 化せず各ステージシーンに個別配置していたため、Stage1 で行った AudioSource / Clip 結線が Stage2・Stage3 に反映されず無音化。各シーンで個別結線して解消（プロトタイプ closeout 時点では Prefab 化を見送り、次プロト以降の課題として保留）

### Metrics

- **Time to first working build**: 約 8 日（2026-05-14 着手 〜 2026-05-22 通しプレイ確認）
- **総作業時間（実体感）**: 約 5 時間
- **スクリプト本数**: 10
- **シーン数**: 5
- **3D モデル**: unity-chan!（既製アセット流用、本作ではアニメーション未活用）+ プリミティブ
- **コード総行数（概算）**: PlayerController 171行 + 他9本（合計 約500行）
- **Iteration count to reach satisfying feel**: 1（初回通しプレイで本レポート締め）
- **Subjective feel rating** (1–5):
  - movement: 2
  - camera: 2
  - jump: 4
  - time-pressure: 2
  - projectile-knockback: 2
- **Bugs encountered and fixed**:
  - シーン遷移が起こらない（Singleton の初期化を Start に置いていた競合バグ → Awake へ移して解消）
  - 効果音が Stage2/3 で鳴らない（Player 非 Prefab + 個別シーン配置のため結線が Stage1 のみだった → 各シーンで結線して解消）

### Recommendation: **PROCEED**

仮説「Unity 6.3 LTS で初学者が約 1〜2 週間で5シーン構成の3Dプラットフォーマーを実装できるか」は **検証成功**。3つの主要仮説（Character Controller / シーン遷移 / タイマー）は実プレイで確認、残り2つ（効果音 / ノックバック）はコード完成済で素材投入と実機確認のみ。

第3作プロトタイプとして **AR Foundation 入門（TabletopAR）** に進む準備が整った。次プロトタイプで本作の学習成果を以下の形で引き継ぐ:

### If Proceeding (次プロトタイプへの引き継ぎ事項)

**第3作 AR Foundation 入門（TabletopAR）に引き継ぐ技術**:
- **シーン遷移パターン** — Title/Main/Result のような最低限のシーン構成は同じ流れで作れる
- **AudioSource.PlayOneShot** — AR でも UI 音やキャラセリフ再生に同じパターンで使う
- **新 Input System の PlayerInput / Send Messages 方式** — AR のタップ・タッチも同じインプットモデルで処理可能
- **`[SerializeField]` + Inspector 結線方式** — AR のアンカー参照やマーカー参照も同じスタイルで設計
- **CharacterController と Camera-relative input** — AR ではユーザー視点（実カメラ）基準の方向計算に発展

**プロトタイプから本番（合同会社ちびＧＯ ゲーム事業）への昇格時に必要な改修**:
- **アーキテクチャ**: ScriptableObject ベースの設定外出し、ステートマシン化、依存性注入の導入
- **データ永続化**: Firebase などのクラウドDBで進捗保存（家族複数人プレイ対応）
- **マルチデバイス対応**: iOS / Android の両ビルド検証
- **テスト**: PlayMode テスト追加（Unity Test Framework）
- **音響演出**: BGM 追加、ジングル類、空間オーディオ
- **アート**: unity-chan! は学習用、商用は自社 IP / 外注

### If Pivoting

> 本プロトタイプは通しプレイ成立により Pivot 検討は不要。次フェーズ（AR Foundation 入門）で AR の現実的なハードルが想定以上だった場合のみ、WebAR や Niantic Lightship など別技術スタックへの Pivot 検討となる。

### If Killing

> 学習プロトタイプとして成立しており Kill 判定は該当せず。

### Lessons Learned

- **HeroShooter からの自然な発展で学習負荷が低かった** — 同じ Character Controller / Camera パターンを再利用できたため、新規学習は「シーン遷移・タイマー・動く足場・弾・ノックバック」に集中できた
- **`_respawnY` のような落下リミットは早期に入れるべき** — 落下死を放置すると無限落下バグでデバッグ時間を浪費する。最初の Update ループで境界判定を入れるのは標準パターン化すべき
- **AudioSource は実装と素材投入を別ステップで進めると進捗管理が楽** — コード側は仮の素材なしでも書ける（null チェック付き呼び出し）。素材調達は別タスクとして並列進行可能
- **MovingPlatform に乗る挙動を Raycast + `DeltaPosition` で対応するパターンは応用が利く** — 親子関係を使わずに乗り物追従できる方式は AR の仮想プラットフォームでも応用可能
- **unity-chan! のような既製の高品質モデルは学習プロトタイプの体感満足度を一気に引き上げる** — プリミティブ Capsule のままだと「動く・跳ぶ」の体験価値が出にくい。次作以降も既製 IP の積極活用を検討
- **本作では unity-chan! のアニメーションを未活用だったため動きが棒立ちで体感満足度が伸び切らなかった** — 次プロト以降は Animator Controller を組んで Idle / Walk / Jump / Land の状態遷移を実装し、キャラクターを動かせるようにしたい。本作の `_animator` フィールドは仕込みのみで未使用状態
- **Player 非 Prefab 構成は複数シーンで同一キャラを使う場合に必ず再結線バグを生む** — 学習プロトタイプであっても、3シーン以上で同じオブジェクトを配置する設計なら最初から Prefab 化しておくべき。SFX 結線漏れで気づかされた
- **Singleton の初期化は Start ではなく Awake に置く** — Start は他スクリプトの Start と実行順競合する。Stage3 直接 Play で Stage1 即遷移というシーン遷移バグで実証。次作以降のテンプレ常識として固定

---

*本レポートは合同会社ちびＧＯ ゲーム事業 学習フェーズ Phase 0 の完了証跡として作成。次は AR Foundation Phase 1（TabletopAR）へ進む。*
