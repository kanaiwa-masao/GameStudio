# Platformer3D Prototype — Setup Guide

> **PROTOTYPE — NOT FOR PRODUCTION.** Standards are intentionally relaxed.

Unity 6.3 LTS 学習プロトタイプ第2作。3D 三人称ジャンプアクションを
**Title → Stage1 → Stage2 → Stage3 → Clear** の完結したフローで作る。

---

## 仮説（何を学ぶか）

1. Unity の **Character Controller でジャンプ・2段ジャンプ** を実装できるか
2. **シーン遷移**（SceneManager.LoadScene）で複数ステージとタイトル/クリア画面を繋げられるか
3. **タイマー UI** とゲームオーバー条件を実装できるか
4. **効果音再生**（AudioSource.PlayOneShot）の基本パターンを習得
5. **カメラ外からの弾**（Object Pool 不要の単純な Instantiate + Destroy）でノックバックさせる

---

## 完成条件（Acceptance Criteria）

- [ ] タイトル画面で Start ボタンを押すと Stage1 が始まる
- [ ] WASD で移動、Space でジャンプ、空中でもう一度 Space で2段ジャンプできる
- [ ] マウスでカメラを回転できる（後方追従）
- [ ] 各ステージに制限時間 UI が表示される
- [ ] 制限時間 0 で Stage1 に戻る（タイムオーバー演出付き）
- [ ] ゴールテープを超えると次ステージへ遷移
- [ ] Stage3 でカメラ外から弾が飛来し、当たるとノックバック
- [ ] ジャンプ・着地で効果音が鳴る
- [ ] Stage3 クリア後、「おめでとう」演出を経てタイトルに戻る

---

## ステージ別の制限時間（仮）

| Stage | 制限時間 | 特徴 |
|---|---|---|
| 1 | 60秒 | 直線+小さな段差、ジャンプ操作に慣れる |
| 2 | 90秒 | 動く足場、隙間ジャンプ |
| 3 | 120秒 | カメラ外から飛来する弾を避けながら進む |

---

## 必要な前提

- **Unity Hub** がインストール済み
- **Unity 6.3 LTS** Editor がインストール済み
- このプロトタイプ用に **新規 3D (URP) プロジェクト** を作成すること
  - 推奨配置: Unity Hub → New Project → 3D (URP) Core → Project Location = この `Platformer3D/` ディレクトリ → Project Name = `Unity`
  - 結果: `prototypes/Platformer3D/Unity/Assets/` が出来る

---

## ディレクトリ構成

```
prototypes/Platformer3D/
├── README.md              ← このファイル
├── design/
│   └── GDD.md             ← ゲームデザインドキュメント（8セクション）
├── Scripts/               ← C# スクリプト（後で Unity の Assets/ にコピー）
├── Prefabs/               ← プレハブ素材の置き場（参考用）
├── Audio/                 ← 効果音素材の置き場（Jump.wav, Land.wav 等）
└── Unity/                 ← Unity プロジェクト本体（ユーザーが作成）
    └── Assets/
        └── Platformer3D/
            ├── Scenes/    (Title, Stage1, Stage2, Stage3, Clear)
            ├── Scripts/   (PlayerController, GameManager, TimerUI, Projectile…)
            ├── Prefabs/   (Player, MovingPlatform, Goal, Bullet)
            ├── Audio/     (Jump.wav, Land.wav)
            └── Materials/ (ステージ配色)
```

---

## 進め方（ロードマップ）

1. **設計**: `design/GDD.md` を読んで仕様を確認
2. **Unityプロジェクト作成**: Unity Hub から新規 3D (URP) プロジェクト
3. **Player 実装**: 移動・カメラ・2段ジャンプ・着地判定
4. **Stage1 シーン構築**: 床・足場・ゴールテープ・タイマーUI
5. **シーン遷移**: Title → Stage1 → Stage2 → Stage3 → Clear → Title
6. **効果音**: ジャンプ・着地 SFX
7. **Stage3 弾飛来**: カメラ外からの弾 + ノックバック
8. **演出**: 「おめでとう」Clear 画面
9. **REPORT.md 作成**: 学びと PROCEED / PIVOT / KILL 判定

---

## ステータス

- 着手日: 2026-05-14
- 完了日: **2026-05-26**
- 現在: **完成 (PROCEED判定)** — Phase 0 closeout 完了、次は Phase 1 (TabletopAR / AR Foundation 入門) へ
- 総作業時間（実体感）: 約 5 時間

### 進捗実績（2026-05-26 closeout 完了時点）
- ✅ Unityプロジェクト作成（URP）
- ✅ 5シーン作成（Title / Stage1 / Stage2 / Stage3 / Clear）
- ✅ スクリプト10本作成（Player・Camera・GameManager・Timer・Goal・MovingPlatform・Projectile・ProjectileSpawner・TitleScene・ClearScene）
- ✅ unity-chan! 3Dモデル導入（アニメーション未活用は次プロト以降の課題）
- ✅ Projectile.prefab 作成
- ✅ 各シーン内の構築・Inspector結線・通しプレイ動作 検証済
- ✅ 効果音ファイル投入・全ステージで再生確認済（Jump.wav / Land.wav）
- ✅ REPORT.md 完成（PROCEED 判定、Lessons Learned 記入済）

### 関連ドキュメント
- 週次マイルストーン: [`MILESTONES.md`](./MILESTONES.md)
- 検証中の課題一覧: [`design/ISSUES.md`](./design/ISSUES.md)
- ゲームデザイン仕様: [`design/GDD.md`](./design/GDD.md)
