# TabletopAR Prototype — Setup Guide

> **PROTOTYPE — NOT FOR PRODUCTION.** Standards are intentionally relaxed.

Unity 6.3 LTS 学習プロトタイプ第3作。**AR Foundation の最初の一歩**として、
机を検出して AR オブジェクトを配置できるミニアプリを作る。

合同会社ちびＧＯ ゲーム事業 Phase 1 の成果物。

---

## 仮説（何を学ぶか）

1. **AR Foundation のパッケージ構成**を理解できるか（AR Foundation / ARKit XR Plugin / ARCore XR Plugin）
2. **ARSession / XR Origin / ARCameraManager** の役割を理解できるか
3. **Plane Detection**（水平面検出）で机・床・地面が認識できるか
4. **AR Raycast** で画面タップ位置に 3D オブジェクトを配置できるか
5. **Lighting Estimation** で現実の明るさを仮想物に反映できるか
6. **iOS と Android の両方でビルド・実機テスト**できるか（実機が揃わなければ XR Simulation で代替）

---

## 完成条件（Acceptance Criteria）

- [ ] AR Foundation / ARKit XR Plugin / ARCore XR Plugin が Package Manager から導入されている
- [ ] AR シーンに XR Origin / AR Session が配置されている
- [ ] 実機 or XR Simulation で水平面（机・床）が検出される
- [ ] 検出された平面に半透明のメッシュが表示される
- [ ] 画面をタップすると、その位置に Cube または Sphere が配置される
- [ ] 配置されたオブジェクトが現実の明るさに応じて陰影が変わる（Lighting Estimation）
- [ ] iOS or Android のいずれかで実機ビルドが成功する（できれば両方）
- [ ] シーンをリセット（ボタン or 再起動）で配置オブジェクトが消える

---

## 期間と作業時間目安

- **期間**: 2026-05-24 〜 2026-06-13（約3週間）
- **作業時間**: 約40時間（週12〜15時間）
- **学習配分**:
  - 環境構築・パッケージ導入: 6時間
  - AR Foundation samples 写経: 14時間
  - Tabletop AR 自作: 16時間
  - 実機ビルド・デバッグ: 4時間

---

## 必要な前提

- **Platformer3D Phase 0 完了**（`../Platformer3D/REPORT.md` で PROCEED 判定済）
- **Unity 6.3 LTS** + **iOS Build Support** + **Android Build Support** がインストール済
- **Xcode 最新版**（iOS ビルドに必要、macOS App Store から無料）
- **Apple Developer Program 加入**（合同会社ちびＧＯ名義、年99 USD、Phase 1 中に承認されればOK）
- **iPhone 実機**（できれば、なければ XR Simulation で進める）
- **AR Foundation samples リポジトリ**: `../arfoundation-samples-reference/` にクローン済

---

## ディレクトリ構成

```
prototypes/TabletopAR/
├── README.md              ← このファイル
├── design/
│   └── GDD.md             ← ゲームデザインドキュメント（学習プロトタイプなので最小限）
├── Scripts/               ← C# スクリプト（後で Unity の Assets/ にコピー）
├── Prefabs/               ← 配置用 3D オブジェクトのプレハブ
└── Unity/                 ← Unity プロジェクト本体（ユーザーが作成）
    └── Assets/
        └── TabletopAR/
            ├── Scenes/    (AR.unity)
            ├── Scripts/   (PlaneSpawner, RaycastPlacer, etc.)
            ├── Prefabs/   (PlacedObject)
            └── Materials/ (Plane visualization)
```

---

## 進め方（ロードマップ）

### Week 1（5/24〜5/30）: 環境構築 + サンプル写経
1. Unity Hub から新規 3D (URP) プロジェクトを `Unity/` ディレクトリに作成
2. Package Manager から AR Foundation / ARKit / ARCore を導入
3. `arfoundation-samples-reference/` の SimpleAR シーンを開いて動作確認
4. PlaneDetection シーンを開いて動作確認
5. Build Settings で iOS or Android を選択、ビルド試行

### Week 2（5/31〜6/6）: Tabletop AR 自作
1. 新規シーン `TabletopAR/Scenes/AR.unity` を作成
2. XR Origin + AR Session + AR Plane Manager + AR Raycast Manager 配置
3. タップで Cube / Sphere を配置するスクリプト `RaycastPlacer.cs` を実装
4. Plane の可視化マテリアル（半透明グリッド等）を設定
5. Lighting Estimation を有効化

### Week 3（6/7〜6/13）: 実機テスト + 仕上げ
1. iPhone 実機にビルド（要 Apple Developer 加入承認）
2. 机・床・地面で動作確認
3. リセットボタン実装
4. REPORT.md 作成

---

## ステータス

- 作成日: 2026-05-22（スケルトン）
- 着手日: **2026-05-26**（Platformer3D Phase 0 closeout 完了直後にスタート）
- 現在: **着手中 — Week 1（環境構築 + サンプル写経）**

### 2026-05-26 完了分
- ✅ Unity Hub の iOS Build Support / Android Build Support インストール確認済
- 実機テスト方針: iPhone・Android（古い）両方利用可

### 次セッションの起点（NEXT）
- **Unity 新規 3D (URP) プロジェクトを `prototypes/TabletopAR/Unity/` に作成**
  - Unity Hub → New Project → 3D Core (URP) → Project Location = この `TabletopAR/` ディレクトリ → Project Name = `Unity` → Unity 6.3 LTS
