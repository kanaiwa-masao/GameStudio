# TabletopAR iOS Player Settings 確定値

**日付**: 2026-05-30
**Unity**: 6.3 LTS (6000.3.15f1)

## Build Profiles

- Active Platform: **iOS**

## Player Settings > iOS

### Identification

| 項目 | 値 |
|---|---|
| Company Name | Chibigo |
| Product Name | TabletopAR |
| Version | 0.1.0 |
| Override Default Bundle Identifier | ✅ ON |
| Bundle Identifier | `com.chibigo.tabletopar` |
| Signing Team ID | 空（Xcode側で署名予定） |
| Automatically Sign | OFF |

### Configuration

| 項目 | 値 |
|---|---|
| Scripting Backend | IL2CPP（iOS強制） |
| Api Compatibility Level | .NET Standard 2.1 |
| Camera Usage Description | タブレット上にARオブジェクトを配置するためカメラを使用 |
| Target Device | iPhone + iPad |
| Target SDK | Device SDK |
| Architecture | ARM64 |
| Target minimum iOS Version | 15.0 |
| Requires ARKit support | ✅ ON |
| Automatically add capabilities | ✅ ON |

### 重要メモ

- **Camera Usage Description**：これが空だとARアプリは起動時にカメラ権限ダイアログを出さず動かない（ARアプリ最大の罠）
- **Requires ARKit support ON**：App Store公開時にARKit非対応デバイスからダウンロード不可になる、クラッシュ防止
- **Automatically add capabilities ON**：UnityがXcodeプロジェクトを書き出す際にARKit Capabilityを自動追加

## XR Plug-in Management > iOS

- **Apple ARKit**: ✅ ON（パッケージ導入時点で自動ONになっていたのを確認）

## 次回ビルド時の準備事項

- Mac側に Xcode インストール済みであること（macOSのバージョン要件あり、要確認）
- Apple Developer Program 法人加入済み（合同会社ちびGO、kanaiwa@chibigo-tokai.com、2026-05-27 完了）
- iPhone実機を USB or 無線で Mac に接続
- Xcode で Signing & Capabilities の Team を「合同会社ちびGO」に設定
