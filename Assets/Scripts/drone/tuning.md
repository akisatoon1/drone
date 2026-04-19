# ドローン定数チューニングガイド

## 前提
- Droneの重さ`Mass = 1`.
- 線形摩擦`Linear Damping = 0.05`
- 回転摩擦`Angular Damping = 0.05`

## チューニングが必要な定数

### A. ローター物理定数（`RotorController.cs`）

| 定数 | 現在値 | 決め方 |
|------|--------|--------|
| `thrustCoef` | 0.491 | ホバリング条件から逆算：`4 * thrustCoef * (0.5 * maxRpm) = mass * 9.81` |
| `torqueCoef` | 100.0 | 手作業でがんばる。 計算の仕方だるそう。 |
| `maxRpm` | 10.0 | 任意に設定し、`thrustCoef` を合わせる |

この3つは互いに依存しており、まとめて設定する必要があります。

### B. PIDゲイン（各軸の制御感度）

| 定数 | ファイル | 現在値 | 役割 |
|------|----------|--------|------|
| `coeff`（Yaw） | `Yaw.cs` | 0.1 | 角速度への追従の速さ |
| `coeff`（Pitch） | `Pitch.cs` | 0.1 | ピッチ角への追従の速さ |
| `coeff`（Roll） | `Roll.cs` | 0.1 | ロール角への追従の速さ |

---

## 設計上の制約定数（`DroneController.cs`）

物理チューニングではなく仕様として決める値です。

| 定数 | 現在値 |
|------|--------|
| `minThrottle` / `maxThrottle` | 0 〜 1 |
| `minAngularVelocity` / `maxAngularVelocity` | ±3/2\*π rad/s |
| `minPitchAngle` / `maxPitchAngle` | ±π/4 rad |
| `minRollAngle` / `maxRollAngle` | ±π/4 rad |

---

## チューニングの依存関係

```
Rigidbody.mass
    ↓
thrustCoef・maxRpm（ホバリング条件）
    ↓
torqueCoef（ヨーのスケール感）
    ↓
Yaw/Pitch/Roll の coeff（PID微調整）
```

上から順に決めるのが最も効率的です。

---

## PIDゲインのチューニング手順

現在はP制御のみ（`PID.cs`）。

1. `coeff` を小さい値（0.01）から開始
2. 徐々に増やし、目標に素早く収束するか確認
3. 振動が始まったら手前の値に戻す
4. 振動が残るなら少し下げる

### 注意

P制御のみでは定常偏差が残る場合がある。特にピッチ/ロールで重力の影響が非対称な場合に顕在化するため、将来的にI項・D項の追加を検討する。

---

## エディタからのリアルタイム調整

Playモード中に再コンパイルなしで値を変えるには `[SerializeField]` を使う。

```csharp
// 例: Yaw.cs
[SerializeField] float coeff = 0.1f;
```
