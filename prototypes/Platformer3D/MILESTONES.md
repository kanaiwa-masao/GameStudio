# Platformer3D Phase 0 完了タスク（2026-05-23 完了予定）

> **重要**: 2026-05-22 の動作確認で通しプレイ成立が判明。当初の3.5週間Week 1〜4計画は破棄。本ドキュメントは Phase 0 closeout（最終仕上げ）のチェックリスト。

---

## ✅ 完了済（2026-05-22 時点）

- [x] Unity プロジェクト作成（URP）
- [x] 5 シーン作成・Build Settings 登録（Title/Stage1/Stage2/Stage3/Clear）
- [x] 10 スクリプト実装（Player・Camera・GameManager・Timer・Goal・MovingPlatform・Projectile・ProjectileSpawner・TitleScene・ClearScene）
- [x] unity-chan! 3Dモデル導入
- [x] Projectile プレハブ作成
- [x] Title → Stage1 → Stage2 → Stage3 → Clear 通しプレイ確認
- [x] WASD移動・Space ジャンプ・2段ジャンプ確認
- [x] マウスカメラ回転確認
- [x] タイマー UI・時間切れリセット確認
- [x] ゴール接触での次ステージ遷移確認
- [x] AudioSource コード実装確認（PlayerController.cs 26-29 / 67-68 / 89 / 95 / 149-153 行）

## ⏳ 残作業（Phase 0 closeout）

### ユーザー作業

#### Step 1: 効果音の投入（30〜45分）
- [ ] フリー素材サイト（効果音ラボ または OtoLogic）から Jump 用・Land 用の .wav をダウンロード
- [ ] `Unity/Assets/Platformer3D/Audio/` に配置（`Jump.wav` / `Land.wav` などの名前で）
- [ ] Unity Editor で Player（プレハブまたは Stage シーン内オブジェクト）を選択
- [ ] AudioSource コンポーネントが付与されているか確認、なければ Add Component → Audio Source
- [ ] PlayerController の `_audioSource` フィールドに自身の AudioSource をドラッグ
- [ ] PlayerController の `_jumpClip` フィールドに Jump.wav をドラッグ
- [ ] PlayerController の `_landClip` フィールドに Land.wav をドラッグ
- [ ] Stage1 を再生 → ジャンプと着地で音が鳴ることを確認
- [ ] 音量が大きすぎる場合は AudioSource の Volume を 0.3〜0.5 に調整

#### Step 2: 通しプレイ動画録画（15分）
- [ ] QuickTime Player を起動 → 「ファイル」→「新規画面収録」
- [ ] マイクを「内蔵マイク」に設定（システム音録音用、可能なら BlackHole 等）
- [ ] Unity Game ビューを全画面化
- [ ] 録画開始 → Title から通しプレイ → Clear → Title 復帰まで
- [ ] 録画停止 → 保存先: `~/Dropbox/00 経営/02 ちびGO/05 クリエイティブ/ゲーム事業検討/Platformer3D_通しプレイ_20260523.mov`

#### Step 3: REPORT.md を仕上げる（15〜30分）
- [ ] `REPORT.md` の `[TODO: ユーザー記入]` マーカーを埋める
  - 総作業時間（体感）
  - Subjective feel rating（movement / camera / jump / time-pressure / projectile-knockback の 1〜5）
  - Bugs encountered（あれば概要）
  - 個別の Lessons Learned

#### Step 4: Apple Developer Program 加入手続き（合同会社ちびＧＯ名義）
- [ ] D-U-N-S Number 取得申請（Dun & Bradstreet、無料、`https://developer.apple.com/jp/enrollment/duns-lookup/`）
- [ ] D-U-N-S 取得後（数日かかる場合あり）、`developer.apple.com/jp/programs/enroll/` から法人加入手続き
- [ ] 「Organization（法人）」を選択
- [ ] 法人情報入力（合同会社ちびＧＯ、本社：愛知県岡崎市）
- [ ] 年会費 99 USD 決済
- ※ 承認まで 1〜2週間かかる場合あり。Phase 1 学習は Unity の XR Simulation で進められるためブロッカーにならない

### Claude 作業（自動進行中）

- [x] REPORT.md ドラフト作成（このタイミングで作成済、上記 Step 3 でユーザーが TODO 部分を埋める）
- [ ] AR 学習ロードマップ rev2 作成（前倒し版、Dropbox に保存）
- [ ] arfoundation-samples リポジトリのクローン手順案内
- [ ] Phase 1 (TabletopAR) 開始準備ドキュメント

---

## Phase 0 完了判定（5/23 終了時点でチェック）

すべて ✅ なら Phase 0 完成 → Phase 1 へ進む:

- [ ] Step 1〜3 完了
- [ ] README.md ステータスが「完成 (PROCEED判定)」になっている
- [ ] REPORT.md の TODO がすべて埋まっている
- [ ] 通しプレイ動画が Dropbox に保存されている
- [ ] Apple Developer Program 加入申請開始済（承認待ちでOK）
- [ ] arfoundation-samples が `prototypes/arfoundation-samples-reference/` にクローン済

---

## 直後の Phase 1 計画（5/24 開始）

詳細は `ゲーム事業検討/AR学習ロードマップ_20260523_rev2.docx`（Dropbox）参照。

- 期間: 2026-05-24 〜 2026-06-13（3週間）
- 成果物: `prototypes/TabletopAR/` — 机を検出して AR オブジェクトを置けるミニアプリ
- 学習: AR Foundation の Plane Detection / AR Raycast / Lighting Estimation
