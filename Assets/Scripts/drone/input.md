# Drone Input — Unity 検証手順

ゲームパッド/キーボードで `throttle / targetAngularVelocity / targetPitchAngle / targetRollAngle` を操作する `DroneInput` の動作確認手順。

## 入力マッピング (Mode 2)

| Action | Gamepad | Keyboard |
|---|---|---|
| Throttle (レート式・保持) | 左スティック Y | W (+) / S (-) |
| Yaw (角速度) | 左スティック X | D (+) / A (-) |
| Pitch (角度) | 右スティック Y | ↑ (+) / ↓ (-) |
| Roll (角度) | 右スティック X | → (+) / ← (-) |

- Throttle はレート式: スティック入力分だけ毎フレーム積分し、離しても現在値で保持する。
- Pitch/Roll/Yaw は直接マッピング: スティック値 [-1,1] を ±max にスケール、離すと target=0 に戻る。

## ステップ A: アセット取り込み確認

1. Unity Editor をフォアグラウンドにして外部ファイル変更を再 import させる。
2. `Window > General > Console` を開き、**コンパイルエラー / import エラーがないこと**を確認。
3. Project ウィンドウで `Assets/InputSystem_Actions.inputactions` をダブルクリック → Input Actions エディタを開く。
4. 左 "Action Maps" 列に `Player / Drone / UI` の3マップが並んでいること。
5. `Drone` を選択 → `Throttle / Yaw / Pitch / Roll` の4 Action があり、各々に Gamepad binding と 1D Axis composite (positive/negative の子) が紐付いていること。

> ⚠️ Input Actions エディタで何か触った場合は必ず **"Save Asset"** ボタンを押す (押し忘れるとファイルに反映されない)。
> ⚠️ `Drone` マップが見えない場合は composite path の不正など JSON が Unity に拒否された可能性。Console の警告を確認し、必要なら Input Actions エディタから手動で再作成。

## ステップ B: シーン配線

1. `Assets/Scenes/drone.unity` を開く。
2. Hierarchy で **Drone** GameObject を選択。
3. Inspector に `DroneController` が attach されていること、`throttle=0.5`、その他=0 で初期化されていることを確認。
4. Inspector 下部の **"Add Component"** → "Drone Input" を検索して追加。
5. 追加された `DroneInput` の **Actions** フィールドに、Project ウィンドウから `InputSystem_Actions.inputactions` をドラッグ&ドロップ。
6. **Throttle Rate** はデフォルト 0.5 のままで OK (= 全力スティック2秒で 0→1)。
7. シーン保存 (`Ctrl+S`)。

## ステップ C: Play モード動作検証

Play ボタンを押す → Console にエラーが出ないこと、`AngularVelocityGraph` の3つのウィンドウ (Yaw/Pitch/Roll) が画面左に表示されることを確認。各ウィンドウは target (白線) と current (色付き線) の時系列グラフ。

### C-1. Gamepad 各軸テスト

| 操作 | 期待される画面挙動 |
|---|---|
| 左スティックを上に倒す | Inspector の `throttle` が時間と共に増加 (約2秒で 0.5→1.0) |
| 左スティックを下に倒す | `throttle` が減少して 0 で停止 |
| 左スティックを右 | Yaw ウィンドウの target 線が +π×1.5 方向に振れ、current 線が追従 (機体が時計回りに回転) |
| 左スティックを左 | Yaw が逆方向 |
| 右スティックを上 | Pitch target が +π/4、機首が上がる |
| 右スティックを下 | Pitch が -π/4 |
| 右スティックを右 | Roll target が +π/4、機体が右に傾く |
| 右スティックを左 | Roll が逆方向 |
| スティックを離す | Pitch/Roll/Yaw target が 0 に戻る。**Throttle は現在値で保持** |

### C-2. Keyboard フォールバックテスト

パッド未接続でも以下が動くこと:
- `W` で throttle 増、`S` で減
- `D` で yaw+、`A` で yaw-
- `↑` で pitch+、`↓` で pitch-
- `→` で roll+、`←` で roll-

すべて `AngularVelocityGraph` の target 線の動きで確認可能。

### C-3. 境界値テスト

各スティックを最大まで倒して数秒キープ → Console に `System.Exception: ... must be between ...` が出ないこと (出たら DroneInput の Clamp が効いていない)。

### C-4. Throttle 保持テスト

スティックを上に倒して throttle を 0.8 程度まで上げる → スティックを離す → Inspector の `throttle` が 0.8 のまま動かないこと。

### C-5. 同時操作テスト

throttle を 0.6 程度に保持しつつ、右スティックで pitch/roll を振って、機体が4軸同時制御で飛行できること (PID が追従する範囲で)。

## ステップ D: 非破壊確認

1. Play モードを停止。プロジェクトルート `data/pid.csv` が更新され、`time,current,target` のヘッダ + データ行が記録されていること (既存 `DroneController.OnDisable` の CSV 出力が壊れていない)。
2. Console Clear → 再 Play → Stop のサイクルを数回繰り返し、毎回エラーなく動くこと。

## トラブルシューティング

| 症状 | 原因 / 対処 |
|---|---|
| `DroneInput: actions asset is not assigned.` | ステップ B-5 のドラッグ忘れ |
| `Could not find action map 'Drone' in 'InputSystem_Actions'` | ステップ A-5 で `Drone` マップが Unity に認識されていない。Input Actions エディタから手動で再作成 + Save Asset |
| スティックを動かしても何も起きない | `Edit > Project Settings > Player > Active Input Handling` が `Input System Package (New)` または `Both` になっているか確認 |
| キーボードだけ効いてパッドが効かない | `Window > Analysis > Input Debugger` でパッドが認識されているか確認 |
| Play 中に `Throttle must be between ...` が throw される | DroneInput の Clamp が機能していない。スティック値の処理ロジックを再確認 |

## UX 上の注意

- **Throttle はレート式で保持される**: スティックを離した時点の throttle 値で上昇/下降が継続する。ホバリングするには手動で適切な throttle に到達させる必要がある (現状ホバー値の自動算出はしていない)。
- **シーン開始時の初期 throttle = 0.5**: シーン読み込み直後、入力前から半分のスロットルで起動する。
- **Pitch 反転なし**: 右スティック上 = 機首上 (フライトシム慣習の "stick up = nose down" とは逆)。慣れない場合は `DroneInput` に `bool invertPitch` の追加を検討。

## 関連ファイル

- [DroneInput.cs](DroneInput.cs) — 入力読み取り MonoBehaviour
- [DroneController.cs](DroneController.cs) — 4つの公開 target フィールドと min/max 定数
- [Assets/InputSystem_Actions.inputactions](../../InputSystem_Actions.inputactions) — Drone マップを含む
- [AngularVelocityGraph.cs](AngularVelocityGraph.cs) — Yaw/Pitch/Roll の target/current 可視化
