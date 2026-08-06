# PlaneDetectionMode シーン構成観察メモ

**日付**: 2026-05-30
**参照**: `prototypes/arfoundation-samples-reference/Assets/Scenes/PlaneDetection/PlaneDetectionMode/PlaneDetectionMode.unity`

## シーン構成（公式サンプル）

シーン直下に3つのPrefabインスタンスのみ：

| Hierarchy | 役割 |
|---|---|
| `ARF XR Origin Set Up` | AR一式の基盤Prefab（XR Origin + AR Session + Camera一式） |
| `Canvas Template` | UI |
| `Directional Light` | 照明 |

## AR Plane Manager の所在

`ARF XR Origin Set Up` Prefab を展開した中の **XR Origin** GameObject に、**シーン側でAdd Component された** AR Plane Manager がある（青い「+」マーク表示）。

### 公式の流儀（重要）

- ARF XR Origin Set Up Prefab は**固定ベース**として使い回す
- 機能追加（AR Plane Manager / AR Raycast Manager 等）は **XR Origin の Inspectorで Add Component** する
- Prefabには手を入れない（オーバーライドで管理）

→ TabletopAR自作シーンでも、`ARF XR Origin Set Up` Prefabを自プロジェクトにコピーまたは再現し、同じ流儀で運用するのが筋。

## Plane Prefab（AR Plane Debug Visualizer）の構造

AR Plane Managerの Plane Prefab スロットに刺さっていたのは「デバッグ用フル装備版」：

```
AR Plane Debug Visualizer (ルート)
├─ MeshFilter + MeshRenderer    ... 平面メッシュ描画
├─ ARPlane (Unity標準)           ... 平面データ受信
├─ ARPlaneMeshVisualizer        ... ポリゴン自動メッシュ化
└─ Debug Canvas (子)
   ├─ Background
   ├─ Debug Label Offset        ... 「Plane 0 Horizontal Up 10.2cm」等のラベル
   ├─ Debug Label Types
   └─ Debug Label Values
```

### TabletopAR自作版の最小構成

```
TabletopARPlane (自作)
├─ MeshFilter + MeshRenderer (半透明マテリアル)
├─ ARPlane
└─ ARPlaneMeshVisualizer
```

Debug Canvas階層は不要（タブレットゲームの世界観に「Plane 0 Horizontal」と表示されたら台無し）。

## Plane Manager の主要設定

- **Plane Prefab**: 上記の自作Prefabを刺す
- **Detection Mode**: `-1`（=Everything、水平・垂直・斜めすべて検出）。TabletopARは机面のみなので `Horizontal` に絞る予定

## SimpleAR との差分

| 項目 | SimpleAR | PlaneDetectionMode |
|---|---|---|
| ARF XR Origin Set Up | あり | あり（同じPrefab） |
| AR Plane Manager | なし | XR Origin に追加 |
| 切替UI | なし | 同じXR OriginにUI Controllerスクリプトも追加 |

## Week 2 自作シーン設計図

1. 新規シーン `Assets/TabletopAR/Scenes/AR.unity` 作成
2. `ARF XR Origin Set Up` Prefab を自プロジェクトにコピーまたは Hierarchyに配置（要検討：samplesからPrefab持ち込み可否）
3. XR Origin に Add Component：
   - AR Plane Manager（Detection Mode = Horizontal）
   - AR Raycast Manager
4. `TabletopARPlane.prefab` 自作（最小構成版）
5. `RaycastPlacer.cs` 実装（タップで Cube/Sphere を配置）
6. Lighting Estimation 有効化
