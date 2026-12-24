# AI に渡す作業の決まり

このリポジトリは Unity の2Dゲームのひな形か、それを複製して作り始めたゲームです。
タイトルから結果までの画面と、設定・保存・音のしくみは出来ています。
AI は`Game`シーンに遊びを作り、ほかの画面を作品に合わせます。
使い方の詳しい説明は[docs/GUIDE.md](docs/GUIDE.md)にあります。下では GUIDE と書きます。

## 最初にすること

1. Unity Editor を操作できるか確かめる。開いているシーンの名前を取れなければ、シーンの作業を始めない。GUIDE の「AIをつなぐ」の手順を人に伝える。
2. `ProjectSettings/ProjectVersion.txt`と同じ版の Unity か確かめる。
3. 作る遊びを1〜3文にまとめ、人に確かめる。
4. EditMode と PlayMode のテストを1回通し、始める前の状態に問題が無いことを確かめる。

ひな形を複製して新しいゲームを作るときは、次もする。

- Product Name と Company Name を作品用に変える。記録の保存場所がこの2つで決まる。
  作者の名前は人に聞く。クレジットの画面でも使う。
- `README.md`を作品用に丸ごと書き直し、`docs/images/`の絵も作品のものに替える。`docs/GUIDE.md`は残す。
- `docs/status.md`は進み具合を書くメモ。作品用に書き直す。使わないなら消す。
- `LICENSE`をどうするか人に聞く。`Assets/StreamingAssets/Licenses/`の文は消さない。

GUIDE は次の節だけ読めば足りる。

| すること | 読む節 |
| --- | --- |
| 遊びを作る | 「操作」「ゲームから使うしくみ」 |
| 画面を足す、変える | 「シーン構成」「画面の見た目」「設定とポーズ」 |
| 記録やクレジットを変える | 「統計・実績の保存」「クレジット」 |
| 使わない機能を消す | 「機能を外す」 |
| 書き出す | 「書き出す」 |

## すでにあるもの

同じ働きのものを新しく作らず、次を使います。
名前空間は`Unity2DTemplate`です。`Scripts/Runtime/Features/`にあるものだけは`Unity2DTemplate.Features`です。
`Instance`の無いものは Inspector でつないで呼びます。シーンかプレハブに置いてあります。

| したいこと | 使うもの |
| --- | --- |
| 画面を移る | `Scene Loader`の`LoadScene("Game")` |
| 点数を結果へ渡す | `GameResult.Score = score;`のあと`LoadScene("Result")`。最高点は自動で残る |
| 手数や時間を競う、ステージごとに記録を分ける | `Result View`の`Best`と`Lower Is Better`、`GameResult.BestStatisticId`。GUIDE の「点数を結果の画面へ渡す」 |
| ステージを選ぶ画面を作る | `Extras.unity`を複製する。GUIDE の「新しいシーンを作る」 |
| ポーズ中か調べる | `GameTime.IsPaused` |
| 強化を選ぶ間などにゲームを止める | `GameTime.SetPaused(true)`。終わったら`false`にする |
| ヒットストップ、スロー | `GameTime.HitStop(0.08f)`、`GameTime.Speed = 0.5f` |
| 遊びの入力を読む | `InputSystem.actions.FindAction("Player/Move")`。`Move`にタッチは入っていないので、次の2つのどちらかで補う |
| 押している所へ動かす | `UiInput.TryGetHeldPoint(out Vector2 point)`を毎フレーム呼ぶ。マウスと指の両方で動く。ボタンの上で押し始めたものは除いてある |
| スマホの画面にスティックやボタンを出す | Unity の`On-Screen Stick`と`On-Screen Button`。GUIDE の「画面を押して遊ぶ」 |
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
| 統計を記録する | `GameProfile.Instance`の`AddStatistic(id, 1)`、`SetHighestStatistic(id, value)`、少ないほどよいなら`SetLowestPositiveStatistic(id, value)` |
| 進み具合を残す | `GameProfile.Instance.SetStatistic(id, 1)`、`GetStatistic(id)`。`StatisticsCatalog`に無い ID は画面に出ない |
| 統計を1つだけ文字で出す | 文字に`StatisticText`を付けて、`Catalog`に`StatisticsCatalog`を入れる |
| 実績を解除する | `GameProfile.Instance.UnlockAchievement(id)` |
| 試しに遊んだ記録を消す | `GameProfile.DeleteAll()`と`PlayerPrefs.DeleteAll()`。Editor のメニューは確認の窓が出るので使わない |
| はい・いいえを聞く | `SettingsMenu`の中の`Confirmation Dialog`の`Show(title, body, onYes)` |
| ポーズと設定 | `SettingsMenu.prefab`。結果などを見せる間は`SettingsMenuController`の`CanOpen`を`false`にする |
| ポーズから別のシーンへ移る | `SettingsMenuController`の`LeaveTo("StageSelect")`。ボタンの On Click から呼ぶ |
| ボタンや行を置く | `Assets/_Project/Prefabs/UI/`のプレハブ |

- 統計・実績・クレジットの中身は`Assets/_Project/Data/Features/`のデータに足す。画面の行は自動で増える。
- 画面に出す統計と実績の ID は、コードで使う前にデータへ足す。
- クリアの印のように見せない記録の ID は、データへ足さない。足すと統計の画面に並ぶ。
- クリアの無いゲームでは`CompleteSession()`を呼ばない。使わない統計と実績は、データと`Game Session Statistics`の欄の両方から ID を消す。
- 次のものは無い。要るなら作る：曲と遊びの効果音、ほかの言葉、キー割り当ての変更、ステージ選択。

## 守ること

- ゲームのコードは`Assets/_Project/Scripts/Runtime/<作品名>/`に置く。名前空間も作品名にする。
- ひな形のコードやプレハブも、作品に合わせて直してよい。足りない機能は足し、使わないものは消す。
- `Game`の`Placeholder`は仮の文字とボタン。遊びの入力を作る前に丸ごと消す。残すと Space や A で押される。
- `Light2D`などの型が見つからなければ、`Unity2DTemplate.Runtime.asmdef`の参照に足す。
- スプライトには光が当たらない。光を使うなら GUIDE の「2Dの光」のとおりに変える。
- シーン・プレハブ・アセットのファイルを文字として書き換えない。Unity Editor か MCP for Unity で編集して保存する。
  操作を決める`InputSystem_Actions.inputactions`は JSON なので、文字として直してよい。
- `.meta`ファイルを消さない。ファイルを移すときは`.meta`も一緒に移す。
- 画面に出すものはコードで作らず、シーンかプレハブに置く。数が変わるもの（弾・行・盤面のマス）はプレハブから生成する。
- 色・文字の大きさ・角の丸みを直接書かない。`ThemedColor`・`ThemedTextSize`・`ThemedCorner`を付ける。
  1色で塗るスプライトも、白い絵に`ThemedColor`を付ける。
- 点数や残り時間は、ポーズのボタンと実績の通知を避けて置く。場所は GUIDE の「遊びの画面で空けておく所」にある。
- 点数のような大きな文字は、`ThemedTextSize`を付けずに大きさを決めてよい。自分で色を決める文字は、`ThemedColor`を付けてからチェックを外す。
- キーで選ぶ画面には`UiMenu`を1つだけ、全部のボタンの親に付ける。遊んでいる間に出すボタンはその外に置く。
- Inspector でつなぐ欄を空のままにするなら、コードの`Tooltip`に「空でもよい」と書く。書かないとテストが失敗する。
- 押さない絵は`Raycast Target`をオフにする。オンのままだと、その上を押しても遊びに届かない。
- 入力は Input System で読む。古い`Input.GetKey`は動かない。
- ゲームの操作は`GameTime.IsPaused`が`false`のときだけ読む。
- `Time.timeScale`を書き換えない。代わりに`GameTime`を使う。
- キーボード・ゲームパッド・タッチのどれでも遊べるようにする。
- 指で押す所は縦横120以上にする（1920×1080のとき）。
- 自分で作るゆれには`GameSettings.ShakeStrength`を掛ける。光には`GameSettings.FlashScale`を掛ける。
- 速さや待ち時間などの調整する値は、ScriptableObject か Inspector に出す。
- `static`の値は Play し直しても残る。足したら`GameResult.cs`の`ResetState`と同じ形で初期化する。
- 遊ぶ画面を足すときは`Game.unity`を複製する。ボタンを並べる画面なら`Extras.unity`を複製する。
  Build Profiles の`Scene List`にも足す。
- 素材を足したら、作者と使用条件を`CreditsCatalog.asset`に書く。使用条件が分からない素材は入れない。

## テスト

- MCP for Unity：`run_tests`を呼び、`get_test_job`で終わるまで待つ。EditMode と PlayMode は別々に流す。
- Unity を閉じているとき：次のコマンドを EditMode と PlayMode で1回ずつ動かす。`-quit`は付けない。終了コードが0なら全部成功、2なら失敗がある。

```text
"<Unity.exe>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/EditMode.xml -logFile Logs/EditMode.log
```

- `Game`の`Placeholder`を消したら、`GamePlaceholderTests.cs`も消す。
- 自分のゲームのテストを足す。PlayMode のテストは全部`ScreenTestBase`を継ぐ。
- ほかのテストが失敗したら、テストではなくゲームのほうを直す。
- GUIDE の「自動テスト」の表にあるものをわざと変えたときだけは、テストを合わせて直す。何を直したか人に伝える。
- 全部の画面の写真が、PlayMode のテストのあとで`Logs/Screens/`に残る。自分のテストの途中で撮るなら`yield return TakePictures("stage1");`と書く。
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
5. `Logs/Screens/`の写真を見て、文字やボタンの重なりが無い。「ゲームの名前」「名前を書く」などの仮の文字も残っていない。
6. 確かめていないことを、確かめたと書かない。
