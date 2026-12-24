# Unity 2D Template

Unityで2Dゲームを作り始めるためのひな形です。
Unityの標準の2Dテンプレートは空のシーンだけです。
このひな形にはメニュー・ポーズ・設定・保存が最初から入っています。
AIにゲームを作らせるときに渡す決まりも[AGENTS.md](AGENTS.md)に入れました。

![タイトルを3種類の配色で並べたもの、設定、ポーズ、結果の画面](docs/images/screens.png)

- タイトル・ゲーム・結果・記録・クレジットの画面がつながっている
- ポーズの画面から、やり直しとタイトルへ戻るを選べる
- 点数が結果の画面に出て、最高点が残る。タイトルにも最高点が出る
- 音量や画面のゆれなどを設定できる。値は次に開いたときも残る
- 統計と実績はデータに足すだけで画面に並び、自動で保存される
- キーボード・マウス・ゲームパッド・タッチで全画面を操作できる
- 文言は日本語で、日本語フォントを同梱している
- 色や文字の大きさは設定ファイル1つで変えられる。3種類の配色が付いている
- ヒットストップ・画面のゆれ・浮かぶ点数・操作のヒントをすぐ使える
- WindowsとWebに書き出せる
- 画面と操作を確かめるテストが約150件ある

遊びの中身は入っていません。`Game`シーンに自分で作ります。
次のものも無いので、要るときは自分で足してください。

- 曲と遊びの効果音（ボタンの音だけは入っている）
- ほかの言葉への切り替え
- キー割り当ての変更
- 複数のセーブとステージ選択

*A Unity 6 starter project for 2D games with a Japanese UI. It includes title, pause, settings, result, statistics, achievements and credits screens, all usable with keyboard, mouse, gamepad and touch. Rules for AI coding agents are in [AGENTS.md](AGENTS.md) (Japanese). MIT licensed.*

## 動作環境

- Unity `6000.6.9f1`。`6.7 LTS`ではまだ確かめていません。`6.3`などの古い版には対応していません。
- Web版を書き出すなら、Unity Hubで`Web Build Support`を足します。
- Git。最初に開いたとき、Unityが下のMCP for Unityを取り寄せるのに使います。

使っているUnityのしくみは次のとおりです。

- 描画：Universal Render Pipeline（2D Renderer）
- 入力：Input System
- 画面：uGUIとTextMesh Pro

### MCP for Unity

AIがUnity Editorを操作するためのパッケージです。`v10.3.0`を使っています。
説明は[作者のページ](https://github.com/CoplayDev/unity-mcp)にあります。

AIを使わないなら、Unityで開く前に外します。
`Packages/manifest.json`から`com.coplaydev.unity-mcp`の行を消してください。
その場合はGitも要りません。

残すときは次のことを知っておいてください。

- 初めて開くと設定の窓が出ます。閉じてもひな形は動きます。
- すでに`unityMCP`の接続設定があると、この版に合わせて書き換えることがあります。
- AIをつないでいる間、使った機能や時間などの情報を開発元へ送ります。
  環境変数`DISABLE_TELEMETRY`を`true`にすると止まります。
- 書き出したゲームには入りません。

## 新しいゲームを始める

1. GitHubの「Use this template」で自分のリポジトリを作り、手元に複製します。
2. Unity Hubでリポジトリのフォルダを開きます。初めは読み込みに数分かかります。
3. `Edit > Project Settings > Player`を開きます。
   Product NameとCompany Nameを作品用に変えます。
   記録の保存場所はこの2つで決まります。
4. [テスト](#自動テスト)を通します。
   次に[Title.unity](Assets/_Project/Scenes/Title.unity)からPlayして一通りの画面を見ます。
5. この`README.md`と`docs/status.md`を作品用に書き直します。元の中身はひな形のものです。
6. `LICENSE`を作品の公開のしかたに合わせて差し替えます。
   ひな形の使用条件の文は`Assets/StreamingAssets/Licenses/`にもあります。こちらは残します。
7. [画面の見た目](#画面の見た目)を選び、`Game`シーンに遊びを作ります。
8. 使わない機能は[機能を外す](#機能を外す)の表のとおりに消します。
9. 公開する前に、手順3と同じ所の`Default Icon`を作品の絵に変えます。

- Product NameかCompany Nameを公開したあとに変えると、それまでの記録は引き継がれません。
- フォルダごと写すときは`Library`を除きます。`origin`も自分のリポジトリに変えます。
- あとからひな形に入った直しは、作ったゲームには届きません。
  要るものはコミットの一覧を見て写します。
- 買った素材を入れたら、リポジトリを公開しないでください。
  多くの素材は、そのままの形で配ることを禁じています。

### AIに作らせるとき

1. Unityでこのフォルダを開きます。初めてなら設定の窓が出ます。
   足りないと表示されたもの（PythonとUV）を入れます。
2. `Window > MCP for Unity > Toggle MCP Window`を開きます。
   出てきた窓の`Configure All Detected Clients`を押します。
3. Claude CodeやCodexを起動し直して、このフォルダを開きます。
   [AGENTS.md](AGENTS.md)の決まりは自動で読まれます。
4. 「開いているシーンの名前を教えて」と頼みます。合っていればつながっています。

最初の頼み方の例です。

> 落ちてくる星を集める30秒のゲームをGameシーンに作って。点数を結果の画面に出して、最高点を残して。終わったらテストを通して。

AIが動いている間は、Unityの窓を最小化しないでください。最小化するとPlayが進みません。

## フォルダ構成

```text
Assets/
├─ StreamingAssets/    # ゲームに付ける使用条件の文
├─ TextMesh Pro/       # TextMesh Proの基本素材
├─ WebGLTemplates/     # Web版のページ
└─ _Project/
   ├─ Art/             # 絵
   ├─ Audio/           # 音とAudioMixer
   ├─ Data/            # 配色と、統計・実績・クレジットのデータ
   ├─ Prefabs/         # 共通のプレハブ（ボタンや行はUI/）
   ├─ Resources/       # 日本語フォントと、使う配色の設定
   ├─ Scenes/
   ├─ Scripts/
   │  ├─ Runtime/      # ゲームで動くコード
   │  └─ Editor/       # Unity Editorのメニュー
   ├─ Settings/        # 描画と入力の設定
   └─ Tests/
```

作るゲームのコードは`Scripts/Runtime/`の下に作品名のフォルダを作って入れます。
外に置くと、テストから呼べません。
ひな形のコードの名前空間は`Unity2DTemplate`です。記録のしくみだけは`Unity2DTemplate.Features`にあります。

## シーン構成

```text
Title ──> Game ──> Result ──> Title（タイトルへ）か Game（もう一回）
  │
  └──> Extras ──> Statistics、Achievements、Credits
```

- `Title`：はじめる、記録、設定、終了
- `Game`：遊びを作る場所。初めは仮の文字とボタンだけがある
- `Result`：点数と最高点
- `Extras`：記録の一覧。統計・実績・クレジットへ進む

### 画面を移る

シーンに置いた`SceneLoader`の`LoadScene`へシーンの名前を渡します。ボタンのOn Clickからも呼べます。

```csharp
sceneLoader.LoadScene("Game");
```

`Title`に置いた`ScreenFader`は全シーンに残り、移動をフェードでつなぎます。
途中のシーンからPlayしたときは、フェードなしで切り替わります。

### 新しいシーンを作る

1. 近いシーンを複製して名前を変えます。
   - 遊ぶ画面：`Game.unity`。カメラ・ポーズ・遊んだ回数の記録がそろっている
   - ボタンを並べる画面：`Extras.unity`。ステージ選択などに使う
2. `File > Build Profiles`の`Scene List`に足します。
3. 移る側のボタンの`On Click`に、新しいシーンの名前を入れます。

ステージを選ぶ画面では次のものを使います。

- 並べ方：`GridLayoutGroup`。[共通プレハブ](#共通プレハブ)に設定のしかたがある
- クリアの印：`stage_1_cleared`のようなIDの[統計](#統計実績の保存)に1を入れて残す
- 最初に選んでおくステージ：`UiMenu`の`First`を`Start`で入れる
- ステージごとの記録：[点数を結果の画面へ渡す](#点数を結果の画面へ渡す)

何も無いシーンから作るときは、`Prefabs`の次のものを置きます。

- `EventSystem.prefab`：キーボードやゲームパッドで画面を操作する
- `AudioManager.prefab`：音を鳴らす
- `GameProfile.prefab`：統計と実績を残す
- `SettingsMenu.prefab`：設定とポーズ

`AudioManager`と`GameProfile`はシーンが替わっても残ります。2つ目は自分で消えるので、全部のシーンに置いてかまいません。

## 画面の見た目

色・文字の大きさ・角の丸みは`Assets/_Project/Data/UiThemes/`の設定ファイルにまとめています。
値を変えると全部の画面が変わります。`Game`のカメラの背景の色もここで決まります。

`Night`（夜）、`Paper`（紙）、`Pop`（ポップ）の3種類があります。標準は夜です。
`Tools > Unity 2D Template > 画面の見た目`で切り替えます。Play中でも切り替わります。

自分の配色を足すときは次の順に作業します。

1. 3種類のどれかを複製して値を変えます。
2. `Assets/_Project/Resources/UiThemeSettings.asset`の`Theme`へ設定します。
3. EditModeのテストを実行します。文字と背景の明るさの比が4.5未満だと失敗します。

ボタンを選んだときと決めたときの音も`UiThemeSettings.asset`に設定します。空にすると鳴りません。

### 共通プレハブ

`Assets/_Project/Prefabs/UI/`にあります。

- `MenuButton`：ボタン
- `SliderRow`：名前・スライダー・数字の行
- `ToggleRow`：名前・スイッチ・オンかオフの文字の行
- `ListRow`：名前と値だけの行（統計で使う）
- `AchievementRow`：実績の行
- `CreditSection`：クレジットの1区切り
- `ScrollList`：行を並べて、入りきらない分を送れる枠（統計と実績で使う）
- `HelpFooter`：選んだ項目の説明とキーの案内を画面の下に出す1行
- `OneTimeHint`：操作を1行で教えるヒント
- `ScreenFader`：シーンを替えるときのフェード

キーとゲームパッドで操作する画面には、`UiMenu`を1つだけ置きます。
ボタンや行を全部入れた親に付けます。
最初の項目が選ばれて、上下キーで移動できます。端まで行くと反対の端へ回ります。

- 横に並べるときは`HorizontalLayoutGroup`を使います。左右キーで移れます。
- 格子に並べるときは`GridLayoutGroup`の`Constraint`を`Fixed Column Count`にします。
- `Back`に「もどる」のボタンを入れると、EscとゲームパッドのBで押せます。
- 項目を増減したときや、押せるかどうかを変えたときは自動で並び直します。
- `ScrollList`にボタンを並べると、選んだボタンが見える所まで自動で送ります。
- 遊んでいる間に出すボタンは`UiMenu`の外に置きます。
  中に置くと、ジャンプなどのキーでも押されてしまいます。

新しく置いた文字や絵には、次のコンポーネントを付けて設定につなぎます。

- `ThemedColor`：色と透け具合
- `ThemedTextSize`：文字の大きさ
- `ThemedCorner`：角の丸み

どれも`Image`と文字に付けます。配色を替えても`Sprite Renderer`の絵の色は変わりません。

## 操作

どの画面もキーボード、マウス、ゲームパッド、タッチのどれでも操作できます。

| 操作 | キーボード | ゲームパッド | タッチ |
| --- | --- | --- | --- |
| 選ぶ | 矢印キー・WASD | 十字ボタン・スティック | 項目に触る |
| 決める | Enter・Space | A | 項目に触る |
| 前の画面へ戻る | Esc | B | 「もどる」に触る |
| ポーズ・設定 | Esc・P | Start | 右上のボタン |
| 値を変える | 左右キー（スイッチはEnterも可） | 左右（スイッチはAも可） | つまみを動かす・行に触る |
| 長い一覧を送る | 上下キー | 十字ボタン・スティック | 指で送る |

- Escは「もどる」のある画面では前の画面へ戻り、ほかの画面では設定かポーズを開きます。
- ブラウザの全画面はEscを押すと終わります。そのためポーズにPも使えます。
  文字を打つゲームではPを外してください。入力欄に打っている間だけは開きません。
- ポーズのキーとボタンは`SettingsMenu.prefab`の`Pause Action`で変えます。
- ほかの操作は`Settings/InputSystem_Actions.inputactions`の`UI`で変えます。
- 画面の右下にキーの案内が出ます。使っている道具に合わせて替わります。
  タッチのときは出ません。
- 案内の文字は自動では変わりません。キーを変えたら`HelpFooter`の文字も直します。
  ボタンの名前はXbox用です。
- 指で押す所は縦横120以上にします（1920×1080のとき）。足りないとPlayModeのテストが失敗します。

遊びの操作は同じファイルの`Player`にあります。
`InputSystem.actions.FindAction("Player/Move")`のように読みます。

| 名前 | キーボードとマウス | ゲームパッド | タッチ |
| --- | --- | --- | --- |
| `Move` | 矢印キー・WASD | 十字ボタン・左スティック | 無い |
| `Jump` | Space | A | 無い |
| `Attack` | 左クリック・Enter | X | 軽く押す |
| `Interact` | E | Y | 無い |
| `Sprint` | 左Shift | 左スティックを押し込む | 無い |

ファイルをダブルクリックすると開く画面で操作を足せます。`Actions`の「＋」を押します。
使わないものは消してかまいません。

## ゲームから使うしくみ

`Unity2DTemplate.Features`は点数の記録・統計・実績に要ります。

```csharp
using Unity2DTemplate;
using Unity2DTemplate.Features;
```

### 点数を結果の画面へ渡す

```csharp
GameResult.Score = score;
sceneLoader.LoadScene("Result");
```

- 点数は0から数え上げます。
- 最高点は`high_score`の統計に残り、結果の画面に「最高」か「新記録」が出ます。
- `Title`の`Best Score`にも最高点が出ます。記録が無い間は出ません。
  ほかの統計を出すときは`Statistic Text`の`Id`を変えます。
- 結果の画面は開いてから0.5秒のあいだ何も受け付けません。
  ゲーム中の連打で飛ばさないためです。

記録の残し方は`Result`の`UI Canvas`に付いた`Result View`で変えます。

- 時間を競う：`Score`に秒数を入れ、`Best`の`Format`を`Duration`にする
- 手数や時間が少ないほどよい：`Lower Is Better`をオンにする
- ステージ別に残す：`GameResult.BestStatisticId`も決める。例：`stage_1_best`
- 残さない：`Best`の`Id`を空にする。`Title`の`Best Score`と、`ResultTests`の記録のテストも消す

### 時間を止める・遅くする

```csharp
if (GameTime.IsPaused) return;  // ポーズ中はゲームの操作を読まない
GameTime.HitStop(0.08f);        // 当たった瞬間に少し止める
GameTime.Speed = 0.5f;          // 半分の速さ。シーンが替わると1に戻る
GameTime.SetPaused(true);       // 強化を選ぶ間などに止める。終わったら false にする
```

- 設定・ポーズ・はいといいえの画面は、開いている間だけ自分でゲームを止めます。
- `Time.timeScale`は`GameTime`が書き換えます。
  ほかの所で書き換えると、ポーズと打ち消し合います。

### ゆれと光

```csharp
[SerializeField] private ScreenShake shake;  // Main Cameraに付いたもの
[SerializeField] private ScreenFlash flash;  // SettingsMenuのScreen Flash

shake.Shake(0.5f);                           // 強さは0〜1
flash.Flash(new Color(1f, 1f, 1f, 0.5f));    // 透け具合が光の強さになる
```

- 設定の「画面のゆれ」と「光を弱める」は自動で掛かります。
- 自分で作ったゆれには`GameSettings.ShakeStrength`を掛けます。
  光には`GameSettings.FlashScale`を掛けます。
- `ScreenFlash`は1秒に3回までしか光りません。速い点滅で気分が悪くなるのを防ぐためです。
- カメラで何かを追うときは、Main Cameraではなく親の`Camera Rig`を動かします。
  Main Cameraを動かすと、ゆれが小さくなります。
- 寄せたり引いたりするときはMain Cameraの`Camera Fitter`の`Size`を変えます。
  カメラの`Size`を直接変えると、元の大きさに戻されます。

### 浮かぶ点数と動きの緩急

```csharp
[SerializeField] private FloatingTexts texts;  // GameのFloating Texts

texts.Show("+100", transform.position);        // ぽんと出て、上へ動いて消える
texts.Show("ミス", transform.position, Color.red);

// 0〜1の進み具合を渡すと、ゆっくり止まる動きになる
transform.position = Vector3.Lerp(from, to, Ease.OutCubic(time / seconds));
```

- 同じ所へ続けて出すと、前の文字が上へよけます。
- 文字の大きさと縁取りは`Prefabs/FloatingText.prefab`で変えます。
- `Ease`には`OutCubic`・`InCubic`・`InOutCubic`・`OutBack`があります。

### 操作のヒント

`Prefabs/UI/OneTimeHint.prefab`を`Game`の`UI Canvas`に置きます。
文は20字までの1行で、道具ごとに変えられます。

```csharp
[SerializeField] private OneTimeHint moveHint;

moveHint.Done();  // プレイヤーが動いたときに呼ぶ。次に遊ぶときも出ない
```

- ヒントごとに`Id`を変えます。
- 初めは画面の下の中央に出ます。自機と重なるなら動かします。
- 2つ目からは`Show On Start`をオフにして、教えたいときに`Show()`を呼びます。

### 画面を押して遊ぶ

```csharp
// Update の中で、押したフレームに調べる
if (UiInput.IsPointerOverUi) return;         // マウスか指がボタンの上にある
if (UiInput.IsTouchOverUi(touchId)) return;  // 指を1本ずつ調べるとき
```

押さない絵は`Image`の`Raycast Target`をオフにします。オンのままだとボタンと同じ扱いになります。

### 2Dの光

スプライトには光が当たりません。`Light 2D`で照らすときは次の順に変えます。

1. `Settings/Renderer2D.asset`の`Default Material Type`を`Lit`にします。
   このあと置いたスプライトから光が当たります。
2. 前からあるスプライトの`Material`を`Sprite-Lit-Default`に変えます。
3. `GameObject > Light > Global Light 2D`を置きます。無いと真っ黒になります。

### 音

```csharp
AudioManager.Instance.PlayBgm(clip);
AudioManager.Instance.PlayBgm(clip, volume: 0.8f, fadeSeconds: 1f);
AudioManager.Instance.StopBgm(fadeSeconds: 1f);
AudioManager.Instance.PlaySe(clip);
AudioManager.Instance.PlaySe(clip, volume: 0.6f, pitch: Random.Range(0.95f, 1.05f));
```

- シーンごとの曲は`Scene Bgm`のコンポーネントに入れると流れます。
  `Title`・`Game`・`Result`に置いてあります。
- `Scene Bgm`の無いシーンでは前の曲が続きます。
- ポーズしている間は曲が半分の大きさになります。
- 同じ効果音がいちどに何度も呼ばれたら、2つまで鳴らします。音が割れるのを防ぐためです。
- 音量の設定は`MainAudioMixer`の`BGM`と`SE`に掛かります。
- 曲に合わせて遊ぶゲームでは、曲を自分の`AudioSource`で鳴らします。
  `Output`を`MainAudioMixer`の`BGM`にして、`GameTime.IsPaused`の間は止めます。

### はい・いいえを聞く

どのシーンの`SettingsMenu`の中にも`Confirmation Dialog`があります。
新しく置かずに、これをつないで使います。

```csharp
[SerializeField] private ConfirmationDialog dialog;

dialog.Show("記録を消しますか？", "元には戻せません。", GameProfile.DeleteAll);
```

- 出している間はゲームが止まります。
- 初めに選ばれているのは「いいえ」です。
- Esc・Start・ゲームパッドのBは「いいえ」と同じです。
- 本文は2行まで入ります。

## 設定とポーズ

| 項目 | 変わるもの | Web版 |
| --- | --- | --- |
| 音楽 | `PlayBgm`で流す曲の音量 | 出る |
| 効果音 | `PlaySe`で鳴らす音の音量 | 出る |
| 画面のゆれ | `ScreenShake`のゆれの強さ | 出る |
| 光を弱める | `ScreenFlash`の光の濃さ | 出る |
| 全画面 | 画面いっぱいの表示と窓の切り替え | 出ない |

- 開いている間はゲームが止まります。
- `Game`では同じ画面をポーズとして使います。見出しやボタンの文字だけをシーンの側で変えています。
- 「やり直す」と「タイトルへ戻る」は`Game`でだけ出ます。
- 書き出したゲームでは、`Game`からほかの窓へ移ったときもポーズします。
  `SettingsMenu`の`Pause When Unfocused`で変えられます。
- `Game`の中で結果やカウントダウンを見せる間は、ポーズを止められます。
  `SettingsMenuController`の`CanOpen`を`false`にします。ボタンとキーの案内も隠れます。
- ポーズに行き先を足すときは`SettingsMenu`の`Buttons`へ`MenuButton`を置きます。
  `On Click`から`SettingsMenuController`の`LeaveTo`を呼び、シーンの名前を渡します。
  4つ並べるならボタンの文字を短くします。
- ゆれや光の値を変えると、その場で見本が出ます。
- Web版で全画面を出さないのは、開き直すと元に戻るためです。iPhoneでは使えません。

項目を足すときは次の順に作業します。
画面に収まる行は5つまでです。すでに5つあるので、使わない行を1つ消してから足します。

1. `GameSettings`に値を足します。
2. `SettingsMenuController`に行の欄と、値を変えるメソッドを足します。
   開いたときの表示は`RefreshRows`で合わせます。
3. `SettingsMenu.prefab`の`Menu`に行を置きます。
   `On Value Changed`へ手順2のメソッドをつなぎます。
4. `SettingsItemsTests`にある項目の並びと、消した行のテストを直します。

## 統計・実績の保存

```csharp
GameProfile.Instance.AddStatistic("enemies_defeated", 1);
GameProfile.Instance.SetHighestStatistic("longest_combo", combo);
GameProfile.Instance.SetLowestPositiveStatistic("best_time_seconds", clearTime);
double count = GameProfile.Instance.GetStatistic("enemies_defeated");
GameProfile.Instance.UnlockAchievement("no_damage");
```

- IDは先に下のデータへ足します。無いIDも記録には残りますが画面には出ません。
- 見せない記録にも使えます。例：遊び方を見たか、進んだステージの番号
- 保存は自動です。シーンが替わるときや終了するときに書き込みます。
- `Game`の`Game Session Statistics`は遊んだ回数と時間を自動で数えます。
  クリアのあるゲームでは、クリアしたときに`CompleteSession()`を呼びます。
- 試しに遊んだ記録は`Tools > Unity 2D Template > 記録と設定を消す`で消せます。

記録は`profile.json`と`PlayerPrefs`の両方に残します。
`profile.json`は`Application.persistentDataPath`にあります。
片方が読めないときは、もう片方を使います。

### 統計を足す

`Assets/_Project/Data/Features/StatisticsCatalog.asset`を開きます。
ID・名前・表示のしかたを足すと、行が自動で並びます。
表示は整数・小数・時間から選べます。6行を超えた分は送って見ます。

### 実績を足す

`Assets/_Project/Data/Features/AchievementCatalog.asset`を開きます。
ID・名前・説明・絵を足すと、行が自動で並びます。4行を超えた分は送って見ます。
絵が空なら「✓」になります。解除すると画面の右上に通知が出ます。

### IDを公開したあとに変えない

IDを変えると前の記録とつながらなくなります。名前や説明は変えてもかまいません。

## クレジット

`Assets/_Project/Data/Features/CreditsCatalog.asset`を開きます。
見出しと本文を書くと、画面に並びます。
素材を足したら、作者と使用条件もここに書きます。
同梱のフォントを使うあいだは「フォントと音」の欄を残してください。

## 機能を外す

表のものを消します。スクリプトは`Scripts/Runtime/Features/`にあります。
シーンを消したら`File > Build Profiles`の`Scene List`からも外します。

| 外すもの | シーンとオブジェクト | データとスクリプト | テスト |
| --- | --- | --- | --- |
| 統計の画面 | `Statistics`、`Extras`の`Statistics Button`、`Title`の`Best Score` | `StatisticsCatalog.asset`、名前が`Statistic`で始まる`.cs`（`StatisticDefinition.cs`は残す）、`ListRow.prefab` | `StatisticsTests`、`StatisticsCatalogTests` |
| 実績 | `Achievements`、`Extras`の`Achievements Button`、`SettingsMenu.prefab`の`Achievement Toast`と、一番上に付いた`AchievementToastView` | `AchievementCatalog.asset`、名前が`Achievement`で始まる4つの`.cs`、`AchievementRow.prefab` | `AchievementsTests`、`AchievementCatalogTests` |
| 記録の画面ぜんぶ | 上の2つと`Extras`、`Credits`、`Title`の`Records Button` | 上の2つと`CreditsCatalog.asset`、名前が`Credit`で始まる3つの`.cs`、`CreditSection.prefab` | 上の2つと`RecordScreensTests` |
| 結果の画面 | `Result`、`Game`の`Placeholder` | `GameResult.cs`、`ResultView.cs` | `ResultTests`、`GamePlaceholderTests` |

- 実績を外したら、`Game Session Statistics`の実績のID2つも空にします。
- クレジットの画面を外したら、フォントの使用条件をほかの場所に書きます。
- 結果を`Game`の中に出すなら、`UiPanelFade`と`UiMenu`を付けたパネルを置きます。

## 日本語フォント

`NotoSansJP-Dynamic`をTextMesh Proの標準のフォントにしています。
画面で使った文字だけ、その場で絵を作ります。
増えた絵は保存するときに自動で消すので、Gitの差分には出ません。

## 書き出す

1. `File > Build Profiles`で`Windows`か`Web`を選びます。
2. `Switch Platform`を押してから`Build`を押します。
3. 書き出し先に`Builds/`の下のフォルダを選びます。ここはGitに入りません。

メニューや文字は画面の大きさに合わせて縮みます。
画面が縦に長いと`Game`のカメラが引くので、左右は切れません。

### Web版

`Assets/WebGLTemplates/Fit16x9`のページを使います。最初から選んであります。

- 狭い枠でも16:9のまま縮むので、画面の端が切れません。
- スマホを縦に持つとボタンが小さくなるので、横向きをすすめる1行を画面の下に出します。
- 記録の置き場所を作品ごとに分けます。同じサイトに置いた別のゲームの記録を消しません。
- タイトルの「終了」は出しません。ゲームの側からブラウザを閉じられないためです。

出す前に知っておくことです。

- 書き出したフォルダの`index.html`を直接開いても動きません。
  手元で試すときは`Build And Run`で開きます。
- 圧縮はGzipにしてあります。[unityroom](https://unityroom.com/)はこのまま送れます。
- GitHub Pagesのように圧縮の設定を変えられない所もあります。
  その場合は`Player > Publishing Settings`を開きます。
  `Decompression Fallback`をオンにします。
- unityroomのように`Build`の中のファイルだけを送る所もあります。
  そこでは`Fit16x9`のページと使用条件の文が送られません。
  クレジット画面の「フォントと音」の欄を残してください。
- itch.ioは更新するたびにゲームのURLを替えることがあります。
  統計と実績は残りますが、音量などの設定は元に戻ります。

## 自動テスト

`Window > General > Test Runner`からEditModeとPlayModeを実行します。
新しいゲームを始めた直後と、画面を変えたあとに実行してください。
コマンドで動かす方法は[AGENTS.md](AGENTS.md)にあります。

- EditMode：つなぎ忘れた欄とボタン・読みにくい配色・データの書き間違いを見つける
- PlayMode：全部の画面を仮想のキーボード・マウス・ゲームパッド・タッチで操作する

テストの間の記録は別の場所に置きます。遊んだ記録は変わりません。

PlayModeを実行すると、全部の画面の写真が`Logs/Screens/`に残ります。
横と縦の比は16:9・21:9・4:3の3つです。文字の重なりは写真を見て確かめてください。
自分のテストの途中で撮るときは`yield return TakePictures("stage1");`と書きます。

`Game`の`Placeholder`を消したら、`GamePlaceholderTests.cs`も消します。
代わりに自分のゲームのテストを書いてください。PlayModeのテストは`ScreenTestBase`を継ぎます。

Inspectorでつなぐ欄を空のままにするときは、コードの`Tooltip`に「空でもよい」と書きます。
書いていない欄が空だとテストが失敗します。

作品に合わせて画面を変えると、テストも直すことがあります。直す所は次のとおりです。

| 変えたもの | 直すファイル |
| --- | --- |
| 遊びのシーンの名前 | `ScreenTestBase`の`GameScene` |
| 設定の項目 | `SettingsItemsTests` |
| ポーズのキー | `PauseTests`、`TitleAndSettingsTests`、`GamepadTests` |
| 結果の画面 | `ResultTests` |
| 画面の下の案内 | `HelpFooterTests` |
| `Game`の`Floating Texts` | `FloatingTextsTests` |

## 使用条件

このひな形のコードと画面は[MIT License](LICENSE)です。作ったゲームは公開や販売ができます。
同梱しているフォント・音・Unityの素材は条件が違います。
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)を見てください。

ひな形とフォントの使用条件の文は、書き出したゲームに自動で入ります。
場所は`StreamingAssets/Licenses/`です。消さずに配ってください。
