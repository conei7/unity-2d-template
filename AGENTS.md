# AI に渡す作業の決まり

このリポジトリは Unity の2Dゲームのひな形か、それを複製して作り始めたゲームです。
タイトルから結果までの画面と、設定・保存・音のしくみは出来ています。
AI は`Game`シーンに遊びを作り、ほかの画面を作品に合わせます。
使い方の詳しい説明は[README.md](README.md)にあります。必要な節だけ読んでください。

## 最初にすること

1. Unity Editor を操作できるか確かめる。開いているシーンの名前を取れなければ、シーンの作業を始めない。README の「AIに作らせるとき」の手順を人に伝える。
2. `ProjectSettings/ProjectVersion.txt`と同じ版の Unity か確かめる。
3. 作る遊びを1〜3文にまとめ、人に確かめる。
4. EditMode と PlayMode のテストを1回通し、始める前の状態に問題が無いことを確かめる。

ひな形を複製して新しいゲームを作るときは、次もする。

- Product Name と Company Name を作品用に変える。記録の保存場所がこの2つで決まる。
- README の題と概要、`docs/status.md`を作品用に書き直す。元の中身はひな形のもの。
- `LICENSE`をどうするか人に聞く。`Assets/StreamingAssets/Licenses/`の文は消さない。

## すでにあるもの

同じ働きのものを新しく作らず、次を使います。
名前空間は`Unity2DTemplate`です。`GameProfile`と記録の画面だけは`Unity2DTemplate.Features`にあります。
`Instance`の無いものは Inspector でつないで呼びます。シーンかプレハブに置いてあります。

| したいこと | 使うもの |
| --- | --- |
| 画面を移る | `Scene Loader`の`LoadScene("Game")` |
| 点数を結果へ渡す | `GameResult.Score = score;`のあと`LoadScene("Result")`。最高点は自動で残る |
| ポーズ中か調べる | `GameTime.IsPaused` |
| 強化を選ぶ間などにゲームを止める | `GameTime.SetPaused(true)`。終わったら`false`にする |
| ヒットストップ、スロー | `GameTime.HitStop(0.08f)`、`GameTime.Speed = 0.5f` |
| 遊びの入力を読む | `InputSystem.actions.FindAction("Player/Move")`。`Move`にタッチは入っていないので作品ごとに作る |
| 押した所がボタンの上か調べる | `UiInput.IsPointerOverUi`（押したフレームの`Update`で見る）。指を1本ずつ調べるなら`UiInput.IsTouchOverUi(touchId)` |
| 最後に使った道具を調べる | `UiInput.Device` |
| 音を鳴らす | `AudioManager.Instance.PlaySe(clip)`、`PlayBgm(clip)` |
| シーンの曲を決める | `Scene Bgm`の`Clip` |
| 画面をゆらす | Main Camera の`ScreenShake`の`Shake(0.5f)`。カメラを動かすときは親の`Camera Rig`を動かす |
| カメラを寄せる、引く | Main Camera の`CameraFitter`の`Size`。カメラの`orthographicSize`は書き換えない |
| 画面を光らせる | `SettingsMenu`の中の`Screen Flash`の`Flash(color)` |
| 「+100」などをその場に出す | `Game`の`Floating Texts`の`Show("+100", position)` |
| 動きに緩急を付ける | `Ease.OutCubic(t)`、`Ease.OutBack(t)`など |
| 操作を1行で教える | `OneTimeHint.prefab`を`UI Canvas`に置く。プレイヤーがその操作をしたら`Done()`を呼ぶ。`Id`はヒントごとに変える |
| 回数・時間・クリアを数える | `Game Session Statistics`。回数と時間は自動。クリアしたら結果へ移る前に`CompleteSession()`を呼ぶ |
| 統計を記録する | `GameProfile.Instance.AddStatistic(id, 1)`、`SetHighestStatistic(id, value)` |
| 進み具合を残す | `GameProfile.Instance.SetStatistic(id, 1)`、`GetStatistic(id)`。`StatisticsCatalog`に無い ID は画面に出ない |
| 統計を1つだけ文字で出す | 文字に`StatisticText`を付けて、`Catalog`に`StatisticsCatalog`を入れる |
| 実績を解除する | `GameProfile.Instance.UnlockAchievement(id)` |
| はい・いいえを聞く | `SettingsMenu`の中の`Confirmation Dialog`の`Show(title, body, onYes)` |
| ポーズと設定 | `SettingsMenu.prefab`。結果などを見せる間は`SettingsMenuController`の`CanOpen`を`false`にする |
| ボタンや行を置く | `Assets/_Project/Prefabs/UI/`のプレハブ |

- 統計・実績・クレジットの中身は`Assets/_Project/Data/Features/`のデータに足す。画面の行は自動で増える。
- 統計と実績の ID は、コードで使う前にデータへ足す。無い ID は記録に残るだけで画面に出ない。
- クリアの無いゲームでは`CompleteSession()`を呼ばない。使わない統計と実績はデータから消す。

## 守ること

- ゲームのコードは`Assets/_Project/Scripts/Runtime/<作品名>/`に置く。名前空間も作品名にする。
- `Game`の`Menu`（クリアするのボタン）は仮のもの。遊びの入力を作る前に消す。残すと Space や A で押される。
- `Light2D`などの型が見つからなければ、`Unity2DTemplate.Runtime.asmdef`の参照に足す。
- スプライトには光が当たらない。光を使うなら README の「2Dの光」のとおりに変える。
- シーン・プレハブ・アセットのファイルを文字として書き換えない。Unity Editor か MCP for Unity で編集して保存する。
- `.meta`ファイルを消さない。ファイルを移すときは`.meta`も一緒に移す。
- 画面に出すものはコードで作らず、シーンかプレハブに置く。数が変わる行や弾だけはプレハブから生成する。
- 色・文字の大きさ・角の丸みを直接書かない。`ThemedColor`・`ThemedTextSize`・`ThemedCorner`を付ける。
- 点数のような大きな文字は、`ThemedTextSize`を付けずに大きさを決めてよい。自分で色を決める文字は、`ThemedColor`を付けてからチェックを外す。
- キーで選ぶ画面には`UiMenu`を1つだけ、全部のボタンの親に付ける。遊んでいる間に出すボタンはその外に置く。
- 押さない絵は`Raycast Target`をオフにする。オンのままだと、その上を押しても遊びに届かない。
- 入力は Input System で読む。古い`Input.GetKey`は動かない。
- ゲームの操作は`GameTime.IsPaused`が`false`のときだけ読む。
- `Time.timeScale`を書き換えない。代わりに`GameTime`を使う。
- キーボード・ゲームパッド・タッチのどれでも遊べるようにする。
- 指で押す所は縦横120以上にする（1920×1080のとき）。
- 自分で作るゆれには`GameSettings.ShakeStrength`を掛ける。光には`GameSettings.FlashScale`を掛ける。
- 速さや待ち時間などの調整する値は、ScriptableObject か Inspector に出す。
- `static`の値は Play し直しても残る。足したら`GameResult.cs`の`ResetState`と同じ形で初期化する。
- 新しいシーンは`Game.unity`を複製して作り、Build Profiles の`Scene List`に足す。遊ぶシーンでなければ`Game Session Statistics`を消す。
- 素材を足したら、作者と使用条件を`CreditsCatalog.asset`に書く。使用条件が分からない素材は入れない。

## テスト

- MCP for Unity：`run_tests`を呼び、`get_test_job`で終わるまで待つ。EditMode と PlayMode は別々に流す。
- Unity を閉じているとき：次のコマンドを EditMode と PlayMode で1回ずつ動かす。`-quit`は付けない。終了コードが0なら全部成功、2なら失敗がある。

```text
"<Unity.exe>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/EditMode.xml -logFile Logs/EditMode.log
```

- `Game`の`Menu`を消したら、`GamePlaceholderTests.cs`も消す。
- 自分のゲームのテストを足す。PlayMode のテストは全部`ScreenTestBase`を継ぐ。
- ほかのテストが失敗したら、テストではなくゲームのほうを直す。
- 画面の流れ・設定の項目・ポーズのキーをわざと変えたときだけは、テストを合わせて直す。直す所は README の「自動テスト」の表にある。何を直したか人に伝える。
- Unity の窓を最小化すると Play が進まない。テストが終わらないときは人に戻してもらう。

## コミット

- 変えたファイルだけを指定して入れる。
- 新しいファイルは`.meta`も一緒に入れる。
- 変えた覚えのない設定やフォントに差分が出たら、入れずに人へ伝える。
- Scene List や Product Name を変えたときの`ProjectSettings`は入れる。

## 作り終えたと言う前に

1. コンパイルエラーと Console のエラーが無い。
2. EditMode と PlayMode のテストが通る。通った数と失敗した数を報告する。
3. `Title`から Play して結果まで進める。やり直しとタイトルへの移動もできる。
4. ポーズを開いて閉じても、ゲームが続きから動く。
5. 「ゲームの名前」「名前を書く」などの仮の文字が画面に残っていない。
6. 確かめていないことを、確かめたと書かない。
