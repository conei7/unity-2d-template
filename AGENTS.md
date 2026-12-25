# AI に渡す作業の決まり

このリポジトリは Unity の2Dゲームのひな形か、それを複製して作り始めたゲームです。
タイトルから結果までの画面と、設定・保存・音のしくみは出来ています。
AI は`Game`シーンに遊びを作り、ほかの画面を作品に合わせます。
使い方の詳しい説明は[docs/GUIDE.md](docs/GUIDE.md)にあります。下では GUIDE と書きます。

## 最初にすること

1. Unity Editor を操作できるか確かめる。開いているシーンの名前を取れなければ、シーンの作業を始めない。GUIDE の「AIをつなぐ」の手順を人に伝える。
   `Start Server`を押していないことが多い。
2. `ProjectSettings/ProjectVersion.txt`と同じ版の Unity か確かめる。
3. EditMode と PlayMode のテストを1回通し、始める前の状態に問題が無いことを確かめる。

GUIDE は次の節だけ読めば足りる。

| すること | 読む節 |
| --- | --- |
| 遊びを作る | 「操作」「ゲームから使うしくみ」 |
| 画面を足す、変える。絵を入れる | 「シーン構成」「画面の見た目」「設定とポーズ」 |
| 記録やクレジットを変える | 「統計・実績の保存」「クレジット」 |
| 使わない機能を消す | 「機能を外す」 |
| 書き出す | 「書き出す」 |

## 新しいゲームを作り始めるとき

ひな形を複製したすぐあとだけ読む。作り終えたら、この節は丸ごと消す。

先に次の5つを1回でまとめて人に聞く。
返事が無いものは仮に決めて進め、仮に決めたことを最後に報告する。

- 遊び。1〜3文にまとめて確かめる
- 作品の題。Product Name に入れる。窓と Web 版のページの題にもなる
- 作者の名前。Company Name とクレジットの画面に使う
- 配色（夜・紙・ポップ）と、アイコンの絵。題や見出しの書体も一緒に変わる。夜は角ゴシック、紙は明朝、ポップは丸ゴシック
- `LICENSE`を作品用に替えるか

決まったら次の順に直す。

1. Product Name と Company Name を変える。記録の保存場所がこの2つで決まるので、遊んで試す前に変える。
2. `README.md`を作品用に丸ごと書き直し、`docs/images/`の絵も作品のものに替える。`docs/GUIDE.md`は残す。
3. 紙かポップにしたら、クレジットに書体の行を足す。書く文は GUIDE の「画面の見た目」にある。
4. `docs/status.md`は進み具合を書くメモ。作品用に書き直す。使わないなら消す。
5. `Game`の`Placeholder`を丸ごと消す。仮の文字とボタンなので、残すと Space や A で押される。
   見出しや点数の文字に使うなら、中の`Heading`を写しておく。`GamePlaceholderTests.cs`も消す。

## すでにあるもの

同じ働きのものを新しく作らず、次を使います。
名前空間は`Unity2DTemplate`です。`Scripts/Runtime/Features/`にあるものだけは`Unity2DTemplate.Features`です。
`Instance`の無いものは Inspector でつないで呼びます。シーンかプレハブに置いてあります。

| したいこと | 使うもの |
| --- | --- |
| 画面を移る | `Scene Loader`の`LoadScene("Game")` |
| 点数を結果へ渡す | `GameResult.Set(score);`のあと`LoadScene("Result")`。最高点は自動で残る |
| 手数や時間を競う | `Result View`の`Best`と`Lower Is Better`。`StatisticsCatalog`の同じ ID も合わせる。難しさなどで記録を分けるなら`GameResult.Set(score, id)`。ステージごとの記録には使わない。GUIDE の「点数を結果の画面へ渡す」 |
| 負けたときに、その場でやり直せる窓を出す | `Prefabs/UI/ChoicePanel.prefab`を`Game`の`UI Canvas`に置き、付いている`UiPanelFade`の`Open()`を呼ぶ。GUIDE の「負けたとき」 |
| 1つ前のシーンへ戻る | `Scene Loader`の`LoadPreviousScene("Game")`。結果の「もう一回」に入れてある。前のシーンが分からないときだけ`Game`を開く |
| ステージのあるゲームにする | Editor で`Unity2DTemplate.Editor.StageSelectMenu.Use()`を呼ぶ。`StageCatalog`に並べたステージが札になり、`Game`では`StageProgress.Number`（1から）で中身を分ける。クリアしたら`CompleteSession()`を呼ぶと次が開く。記録はステージごとに自動で分かれるので`GameResult.Set(score)`でよい。`StageCatalog`の`Best`は`Result View`の`Best`と同じにする。GUIDE の「ステージを選ぶ画面」 |
| ポーズ中か調べる | `GameTime.IsPaused` |
| 強化を選ぶ間などにゲームを止める | `GameTime.SetPaused(true)`。終わったら`false`にする。選ぶ窓は`ChoicePanel.prefab`で作る |
| ヒットストップ、スロー | `GameTime.HitStop(seconds)`、`GameTime.Speed` |
| 遊びの入力を読む | `InputSystem.actions.FindAction("Player/Move")`。`Move`にタッチは入っていないので、次の2つのどちらかで補う |
| 押している所へ動かす | `UiInput.TryGetHeldPoint(out Vector2 point)`を毎フレーム呼ぶ。マウスと指の両方で動く。ボタンの上で押し始めたものは除いてある。払う操作を作るときは押し始めた所も`TryGetHeldPoint(out point, out start)`で受け取る |
| スマホの画面にスティックやボタンを出す | `TouchPad.prefab`を`Game`の`UI Canvas`に置く。`Player`の`Move`と`Jump`にそのまま届く。GUIDE の「画面にスティックとボタンを出す」 |
| 押した所がボタンの上か調べる | `UiInput.IsPointerOverUi`（押したフレームの`Update`で見る）。指を1本ずつ調べるなら`UiInput.IsTouchOverUi(touchId)` |
| 最後に使った道具を調べる | `UiInput.Device` |
| 音を鳴らす | `AudioManager.Instance.PlaySe(clip)`、`PlayBgm(clip)`。跳ぶ・取る・当たるなどの効果音は`Assets/_Project/Audio/Se/`に15個ある。使い分けは GUIDE の「音」 |
| シーンの曲を決める | `Scene Bgm`の`Clip` |
| 画面をゆらす | Main Camera の`ScreenShake`の`Shake(strength)`。強さは0〜1。カメラを動かすときは親の`Camera Rig`を動かす。ボタンや文字をゆらすなら、それをまとめた親に`ScreenShake`を付ける |
| カメラを寄せる、引く | 初めの広さは Main Camera の`Size`で決める。途中で変えるときはコードから`CameraFitter`の`Size`を変える。`orthographicSize`は書き換えない |
| 盤面を、点数やボタンを避けた範囲に収める | Main Camera の`CameraFitter`の`FitTo(bounds, screenArea)` |
| 画面を光らせる | `PauseMenu`の中の`Screen Flash`の`Flash(color)` |
| 「+100」などをその場に出す | `Game`の`Floating Texts`の`Show("+100", position)`。ボタンや文字の上に出すなら、代わりに`Prefabs/UI/FloatingTexts.prefab`を`UI Canvas`に置く。並びはボタンより下、重ねて出す窓より上にする |
| 動きに緩急を付ける | `Ease.OutCubic(t)`、`Ease.OutBack(t)`など |
| 「おわり」の帯や、重ねて出す窓を開け閉めする | パネルに`UiPanelFade`を付けて`Open()`と`Close()`。初めはオフにして保存する |
| 配色の色をコードで使う | `UiThemeSettings.Current.GetColor(UiColorRole.Accent)`。敵・とげ・ミスは`Danger` |
| 残り時間などを、急ぐときだけ強調の色にする | `ThemedColor`の`Changes When Selected`をオンにして`SetSelectedAmount(1f)` |
| 時計を画面に出す | `StatisticDefinition.FormatDuration(seconds, 2)`で「1:23.45」の形にする |
| 体力や残り時間のゲージを出す | `Prefabs/UI/Gauge.prefab`を`UI Canvas`に置く。長さはコードから`Slider`の`value`を0〜1で変える。少なくなったら中の`Fill`の`ThemedColor`に`SetSelectedAmount(1f)`を呼ぶと、危険の色になる |
| 操作を1行で教える | `OneTimeHint.prefab`を`UI Canvas`に置く。キーボード・ゲームパッド・指の3つの文を書き、`Id`はヒントごとに変える。プレイヤーがその操作をしたら`Done()`を呼ぶ |
| 回数・時間・クリアを数える | `Game Session Statistics`。回数と時間は自動。クリアしたらすぐに`CompleteSession()`を呼ぶ。クリアの回数と、そこまでの時間の最速が残る |
| 統計を記録する | `GameProfile.Instance`の`AddStatistic(id, 1)`、`SetHighestStatistic(id, value)`、少ないほどよいなら`SetLowestPositiveStatistic(id, value)` |
| 進み具合を残す | `GameProfile.Instance.SetStatistic(id, 1)`、`GetStatistic(id)`。`StatisticsCatalog`に無い ID は画面に出ない |
| 途中から再開できるようにする、名前を残す | `GameProfile.Instance.SetText(id, text)`と`GetText(id)`。GUIDE の「途中から再開できるようにする」 |
| 統計を1つだけ文字で出す | 文字に`StatisticText`を付けて、`Catalog`に`StatisticsCatalog`を入れる |
| 実績を解除する | `GameProfile.Instance.UnlockAchievement(id)`。通知は自動で出る。`Game`で解除した分は次の画面で出る |
| 試しに遊んだ記録を消す | Play を止めてから、Editor で`Unity2DTemplate.Editor.SaveDataMenu.DeleteAll()`を呼ぶ。書き出したゲームの分も消える。メニューは確認の窓が出るので使わない |
| はい・いいえを聞く | `SettingsMenu`（`Game`では`PauseMenu`）の中の`Confirmation Dialog`の`Show(title, body, onYes)`。記録を消すボタンは`Game`に置かない |
| 設定を変える、ポーズを変える | 設定は`SettingsMenu.prefab`。ポーズはそのバリアントの`PauseMenu.prefab` |
| 結果などを見せる間、ポーズを止める | `SettingsMenuController`の`CanOpen`を`false`にする |
| ポーズから別のシーンへ移る | `SettingsMenuController`の`LeaveTo("Shop")`をボタンの On Click から呼ぶ。ボタンは`PauseMenu.prefab`の`Buttons`で、「つづける」の左に足す |
| ボタンや行を置く | `Assets/_Project/Prefabs/UI/`のプレハブ。縦に並べるボタンは`MenuButton`、横に並べるボタンやステージの札は`BoxButton`。絵や文字は中の`Visual`へ足す。文字は`Label`を複製する。新しく作ると、選んだときに読めなくなる |
| 遊んでいる間に出すボタンを、キーとゲームパッドでも押せるようにする | ボタンに`UiShortcut`を付け、`InputSystem_Actions`に足した操作を`Player/Undo`のように書く |
| 選んだ項目の説明を画面の下に出す | ボタンに付いた`UiSelectableFeel`の`Help Text`。中身が変わる札にはコードから`HelpText`を入れる。指では触るまで出ず、離すと決まる。選ぶのに要ることは札の中にも書く |
| 買えない品物などを薄く見せる | ボタンに付いた`UiSelectableFeel`の`LooksLocked`を`true`にし、押されたらコードで断る。選べて説明も読める。`Interactable`を切ると、キーでは選べなくなる |
| データの数だけ札や行を並べる | `RowList.Resize(rows, count, prefab, parent)` |
| 背景に絵を入れる | `Prefabs/UI/Background.prefab`。`Game`以外の全部の画面に出る。GUIDE の「絵を入れる」 |
| フォントを替える | フォントを`Assets/_Project/Fonts/`に入れ、Editor で`Unity2DTemplate.Editor.FontMenu.Replace(path, boldPath)`を呼ぶ。太字のファイルが無ければ`path`だけを渡す。使用条件の文も替える。GUIDE の「日本語フォント」 |

- 統計・実績・クレジットの中身は`Assets/_Project/Data/Features/`のデータに足す。画面の行は自動で増える。
- 画面に出す統計と実績の ID は、コードで使う前にデータへ足す。
- クリアの印のように見せない記録の ID は、データへ足さない。足すと統計の画面に並ぶ。
- クリアの無いゲームでは`CompleteSession()`を呼ばない。
- 使わない統計と実績は、データと`Game Session Statistics`の欄の両方から ID を消す。「最速クリア」は、ステージのあるゲーム・時間を競うゲーム・決めた時間を生き残るゲームでは消す。
- 次のものは無い。要るなら作る：自機を追うカメラ、曲、ほかの言葉。
  キー割り当ての変更、複数のセーブ、文字の入力欄、縦長の画面も無い。

## 守ること

- ゲームのコードは`Assets/_Project/Scripts/Runtime/<作品名>/`に置く。名前空間も作品名にする。
- ひな形のコードやプレハブも、作品に合わせて直してよい。足りない機能は足す。
- 使わないしくみは、シーンに置いた物・設定の行・操作の割り当てを消す。フォルダにあるだけのプレハブは残してよい。
- `Light2D`や買った素材の型が見つからなければ、参照を足す。
  場所は`Unity2DTemplate.Runtime.asmdef`。相手に asmdef が無いときは GUIDE の「フォルダ構成」のとおりに作る。
- スプライトには光が当たらない。光を使うなら GUIDE の「2Dの光」のとおりに変える。
- Bloom などの後処理は、`Assets/`にファイルで作った Volume Profile に足す。強さは0より大きくして保存する。
  シーンの中だけに作ったものやコードで足したものは、書き出したゲームで消える。
  Main Camera の`Post Processing`もオンにする。
- シーン・プレハブ・アセットのファイルを文字として書き換えない。Unity Editor か MCP for Unity で編集して保存する。
  操作を決める`InputSystem_Actions.inputactions`は JSON なので、文字として直してよい。
- `.meta`ファイルを消さない。ファイルを移すときは`.meta`も一緒に移す。
- 画面に出すものはコードで作らず、シーンかプレハブに置く。数が変わるもの（弾・行・盤面のマス）はプレハブから生成する。
- 色・文字の大きさ・角の丸みを直接書かない。`ThemedColor`・`ThemedTextSize`・`ThemedCorner`を付ける。
  題・見出し・ボタン・点数の文字には`ThemedFont`も付ける。配色の書体になる。
  1色で塗るスプライト・タイルマップ・粒（Particle System）も、白い絵に`ThemedColor`を付ける。
- 配色に無い色（ブロックの7色など）は、ScriptableObject か Inspector に出す。
  配色と一緒に変えたい色なら、`UiColorRole`と`UiTheme`に足す。
- 画面の形で映る広さが変わる。16:9より横長なら左右が、縦長なら上下が広く映る。地面と背景は広めに作る。
  画面の端の場所は、カメラの`orthographicSize`と`aspect`からその都度出す。
- 点数や残り時間は、右上のポーズのボタンを避けて置く。場所は GUIDE の「遊びの画面で空けておく所」にある。
- 点数のような大きな文字は、`ThemedTextSize`を付けずに大きさを決めてよい。自分で色を決める文字は、`ThemedColor`を付けてからチェックを外す。
- キーで選ぶ画面には`UiMenu`を1つだけ、全部のボタンの親に付ける。遊んでいる間に出すボタンはその外に置く。
  クイズやカードのようにボタンを選ぶ遊びなら、そのボタンも`UiMenu`に入れる。
  選んだボタンは、押せなくしても選んだままになる。「次へ」などを出したら`SetSelectedGameObject`で選ぶ。
- Inspector でつなぐ欄を空のままにするなら、コードの`Tooltip`に「空でもよい」と書く。書かないとテストが失敗する。
  シーンのほか、そこから生成するプレハブとデータの欄も調べている。
- 押さない絵は`Raycast Target`をオフにする。オンのままだと、その上を押しても遊びに届かない。
- 入力は Input System で読む。古い`Input.GetKey`は動かない。
- ゲームの操作は`GameTime.IsPaused`が`false`のときだけ読む。
- `Time.timeScale`を書き換えない。代わりに`GameTime`を使う。
- キーボード・ゲームパッド・タッチのどれでも遊べるようにする。
- 指で押す所は縦横120以上にする（1920×1080のとき）。見た目を小さくするなら`Raycast Padding`を負の値にして広げる。
  `MenuButton`と`BoxButton`は見た目より上下に12ずつ広いので、縦の間を24以上空ける。
- 取る・当たる・やられる・クリアのときは効果音を鳴らす。音は Inspector でつなぐ。
- 自分で作るゆれには`GameSettings.ShakeStrength`を掛ける。光には`GameSettings.FlashScale`を掛ける。
- 調整する値は ScriptableObject か Inspector に出す。速さや待ち時間のほか、止める秒数・ゆれの強さ・音量も入る。
- `static`の値は Play し直しても残る。足したら`GameResult.cs`の`ResetState`と同じ形で初期化する。
  同じ形にしておけば、テストでも1件ごとに元へ戻る。
- 遊ぶ画面を足すときは`Game.unity`を複製し、写ってきた前の遊びの物を消す。ボタンを並べる画面なら`Extras.unity`を複製する。
  Build Profiles の`Scene List`にも足す。
- 素材を足したら、作者と使用条件を`CreditsCatalog.asset`に書く。使用条件が分からない素材は入れない。
- 買った素材を入れたリポジトリは公開しない。公開してあるなら、入れずに人へ伝える。
- 使用条件を書いた次の2つは消さない。
  `Assets/StreamingAssets/Licenses/`と`THIRD-PARTY-NOTICES.md`

## テスト

- MCP for Unity：`run_tests`を呼び、`get_test_job`で終わるまで待つ。EditMode と PlayMode は別々に流す。
- Unity を閉じているとき：次のコマンドを EditMode と PlayMode で1回ずつ動かす。`-quit`は付けない。終了コードが0なら全部成功、2なら失敗がある。

```text
"<Unity.exe>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/EditMode.xml -logFile Logs/EditMode.log
```

- 自分のゲームのテストを`Assets/_Project/Tests/`の`EditMode`と`PlayMode`に足す。PlayMode のテストは全部`ScreenTestBase`を継ぐ。
- 遊んでいる途中で開く窓は、自分のテストで大きさを調べる。`AssertFingerSized`が使える。
- 物が画面に出ているかは`IsShown("UI Canvas/Fail Panel")`で調べる。`GameObject.Find`は消してある物も返すことがある。
- ほかのテストが失敗したら、テストではなくゲームのほうを直す。
- 使わない機能のテストは自分で飛ぶ（Skipped）。失敗ではないので直さない。
- GUIDE の「自動テスト」の表にあるものをわざと変えたときだけは、テストを合わせて直す。何を直したか人に伝える。
- 全部の画面の写真が、PlayMode のテストのあとで`Logs/Screens/`に残る。
  自分のテストの途中でも`TakePictures("stage1", AssertOnScreen)`で撮れる。ボタンが画面に収まっているかも調べる。
- Unity の窓を最小化すると Play が進まない。テストが終わらないときは人に戻してもらう。

## 書き出し

テストを通し、シーンを保存してから書き出す。

- Unity を開いているとき：Editor で次のどちらかを呼ぶ。
  Web 版は初めに10分ほどかかる。その間 Unity は返事をしない。終わると Console に「書き出した」と出る。
  - `Unity2DTemplate.Editor.BuildMenu.BuildWeb()`
  - `Unity2DTemplate.Editor.BuildMenu.BuildWindows()`
- Unity を閉じているとき：次のコマンドを動かす。Windows 版は`BuildWindows`にする。終了コードが0なら成功、1なら失敗。

```text
"<Unity.exe>" -batchmode -projectPath . -executeMethod Unity2DTemplate.Editor.BuildMenu.BuildWeb -logFile Logs/Build.log
```

- `Builds/WebGL/`か`Builds/Windows/<題>/`に出る。入るのは Build Profiles の`Scene List`でチェックの付いたシーン。
- Windows 版は題の名前のフォルダだけを配る。隣の`DontShipIt`の付くフォルダには、この PC のフォルダの名前が書いてある。
- Web 版の`index.html`は直接開いても動かない。Unity に付いてくる小さなサーバーを動かし、`http://localhost:8080/`を開く。
  `<Editor>`は`Unity.exe`のあるフォルダ。

```text
"<Editor>/Data/MonoBleedingEdge/bin/mono.exe" "<Editor>/Data/PlaybackEngines/WebGLSupport/BuildTools/SimpleWebServer.exe" Builds/WebGL http://localhost:8080/
```

## コミット

- 変えたファイルだけを指定して入れる。
- 新しいファイルは`.meta`も一緒に入れる。
- 配色を替えたあとに保存したシーンとプレハブには、文字と絵の色の差分も出る。これは入れる。
- 変えた覚えのない設定やフォントに差分が出たら、入れずに人へ伝える。
  `UniversalRenderPipelineGlobalSettings.asset`の差分は書き出すと出る。これは元へ戻してよい。
- Scene List や Product Name を変えたときの`ProjectSettings`は入れる。

## 作り終えたと言う前に

1. コンパイルエラーと Console のエラーが無い。
2. EditMode と PlayMode のテストが通る。通った数・失敗した数・飛んだ数を報告する。
3. `Title`から Play して結果まで進める。やり直しとタイトルへの移動もできる。
4. ポーズを開いて閉じても、ゲームが続きから動く。
5. `Logs/Screens/`の写真を見て、文字やボタンの重なりが無い。「ゲームの名前」「名前を書く」「キーの操作を書く」「見出しを書く」などの仮の文字も残っていない。
6. 使わない設定の行が残っていない。曲が無ければ「音楽」、ゆれが無ければ「画面のゆれ」を消す。
7. この決まりを作品に合わせて直してある。
   - 「新しいゲームを作り始めるとき」の節と、使わなかったしくみの行を消す。
   - 作品で決めたことと、ひな形から変えた所を足す。GUIDE はひな形の説明のまま残る。
8. 仮に決めたことと、まだ確かめていないことを報告する。確かめていないことを、確かめたと書かない。
   題・作者の名前・配色・アイコン・`LICENSE`を仮に決めたなら、それも書く。
