# 使い方

ひな形の中身と、ゲームの作り方の説明です。必要な節だけ読んでください。
ひな形から始めたゲームでも、このファイルは残しておくと役に立ちます。
書いてあるのは初めの姿です。作品で変えた所は`AGENTS.md`のほうが正しいと考えてください。

ひな形は<https://github.com/conei7/unity-2d-template>にあります。
あとから入った直しを写すときは、ゲームを作り始めた日よりあとのコミットだけを見れば足ります。

- 始める前：[AIをつなぐ](#aiをつなぐ)、[フォルダ構成](#フォルダ構成)、[シーン構成](#シーン構成)
- 遊びを作る：[操作](#操作)、[ゲームから使うしくみ](#ゲームから使うしくみ)
- 画面を変える：[画面の見た目](#画面の見た目)、[設定とポーズ](#設定とポーズ)、[機能を外す](#機能を外す)
- 記録を残す：[統計・実績の保存](#統計実績の保存)、[クレジット](#クレジット)
- 仕上げる：[自動テスト](#自動テスト)、[書き出す](#書き出す)

## AIをつなぐ

1. Unityでこのフォルダを開きます。初めてなら設定の窓が出ます。
   足りないと表示されたもの（PythonとUV）を入れます。
2. `Window > MCP for Unity > Toggle MCP Window`を開きます。
   出てきた窓の`Configure All Detected Clients`を押します。
3. 同じ窓の`Start Server`を押します。初めてなら確認の窓で`Start`を押します。
   `Session Active`と出れば、Unityの側の用意は終わりです。
4. Claude CodeやCodexを起動し直して、このフォルダを開きます。
   [AGENTS.md](../AGENTS.md)の決まりは自動で読まれます。
5. 「開いているシーンの名前を教えて」と頼みます。合っていればつながっています。

`Start Server`はUnityを開くたびに押します。
自動で始めるには、同じ窓の`Advanced`を開きます。
`Auto-Start Server on Editor Load`をオンにします。

AIが動いている間は、Unityの窓を最小化しないでください。最小化するとPlayが進みません。

AIをつないでいる間、MCP for Unityは使った機能や時間などの情報を開発元へ送ります。
環境変数`DISABLE_TELEMETRY`を`true`にして、PCを再起動すると止まります。

## フォルダ構成

```text
Assets/
├─ StreamingAssets/    # ゲームに付ける使用条件の文
├─ TextMesh Pro/       # TextMesh Proの基本素材
├─ WebGLTemplates/     # Web版のページ
└─ _Project/
   ├─ Art/             # 絵
   ├─ Audio/           # 効果音とAudioMixer
   ├─ Data/            # 配色と、統計・実績・クレジットのデータ
   ├─ Fonts/           # 日本語フォント
   ├─ Prefabs/         # 共通のプレハブ（ボタンや行はUI/）
   ├─ Resources/       # 使う配色の設定
   ├─ Scenes/
   ├─ Scripts/
   │  ├─ Runtime/      # ゲームで動くコード
   │  └─ Editor/       # Unity Editorのメニュー
   ├─ Settings/        # 描画と入力の設定
   └─ Tests/
```

作るゲームのコードは`Scripts/Runtime/`の下に作品名のフォルダを作って入れます。
外に置くと、テストから呼べません。
ひな形のコードの名前空間は`Unity2DTemplate`です。
`Scripts/Runtime/Features/`にあるものだけは`Unity2DTemplate.Features`です。

`Light2D`や買った素材の型が見つからないときは、参照を足します。
`Scripts/Runtime/`の`Unity2DTemplate.Runtime.asmdef`を開きます。
`Assembly Definition References`に相手を入れてください。

- 素材に`asmdef`が無い：素材のコードが入ったフォルダに作ってから足す
- その中に`Editor`フォルダがある：そこにも作り、対象を`Editor`だけにする

## シーン構成

```text
Title ──> Game ──> Result ──> Title（タイトルへ）か、遊んでいたシーン（もう一回）
  │
  └──> Extras ──> Statistics、Achievements、Credits
```

- `Title`：はじめる、記録、設定、終了
- `Game`：遊びを作る場所。初めは仮の文字とボタンだけがある
- `Result`：点数と最高点
- `Extras`：記録の一覧。統計・実績・クレジットへ進む
- `StageSelect`：ステージを選ぶ画面。初めは使わない設定で、書き出しにも入らない。
  [使い始め方](#ステージを選ぶ画面)

### 画面を移る

どのシーンにも`Scene Loader`があります。`LoadScene`へシーンの名前を渡します。ボタンのOn Clickからも呼べます。

```csharp
sceneLoader.LoadScene("Game");
```

`Title`に置いた`ScreenFader`は全シーンに残り、移動をフェードでつなぎます。
途中のシーンからPlayしたときは、フェードなしで切り替わります。

### 新しいシーンを作る

1. 近いシーンを複製して名前を変えます。
   - 遊ぶ画面：`Game.unity`。カメラ・ポーズ・遊んだ回数の記録がそろっている。
     遊びを作ったあとなら、写ってきた前の遊びの物を消す
   - ボタンを並べる画面：`Extras.unity`。
     曲が前の画面のまま続くので、ゲームから戻る画面なら`Scene Bgm`を置いて曲を入れる
2. `File > Build Profiles`の`Scene List`に足します。
3. 移る側のボタンの`On Click`に、新しいシーンの名前を入れます。

ステージごとにシーンを分けるなら、複製する前に点数の表示や負けたときの窓をプレハブにします。
あとで直す所が1つで済みます。ポーズは初めから`PauseMenu.prefab`の1つにまとめてあります。

シーンを分けずに1つの`Game`で面を替えるときも、面ごとに`Game`を開き直します。
開き直さないと、クリアの回数が1回しか増えません。
[ステージを選ぶ画面](#ステージを選ぶ画面)を使うなら、面の番号は自動で覚えます。
使わないなら`static`で覚えてから、`SettingsMenuController`の`Retry`を呼びます。
`static`の値はタイトルへ戻っても残ります。最初の面から始める所で番号を戻してください。
UnityでPlayし直したときも残るので、`GameResult.cs`の`ResetState`と同じ形でも戻します。

札をコードから並べる画面では、1枚ずつ違う名前を付けます。前に選んだ札を名前で探すためです。
`RowList.Resize`で並べると自動で付きます。

何も無いシーンから画面を作るときは、`Extras.unity`から次の3つを写します。
音を聞く設定と、画面に合わせて縮む設定が付いているためです。

- カメラ
- `UI Canvas`
- `Scene Loader`

そのあと、`Prefabs`の次のものを置きます。

- `EventSystem.prefab`：キーボードやゲームパッドで画面を操作する
- `AudioManager.prefab`：音を鳴らす
- `GameProfile.prefab`：統計と実績を残す
- `SettingsMenu.prefab`：設定。遊ぶ画面には代わりに`PauseMenu.prefab`を置く

`AudioManager`と`GameProfile`はシーンが替わっても残ります。2つ目は自分で消えるので、全部のシーンに置いてかまいません。

### ステージを選ぶ画面

`Tools > Unity 2D Template > ステージを選ぶ画面を使う`を押すと使い始めます。
`Title`の「はじめる」が`StageSelect`へ進むようになり、`Scene List`にも入ります。

ステージは`Data/Features/StageCatalog.asset`の`Stages`に並べます。初めは仮の10個です。

- `Id`：記録を残すときの名前。公開したあとは変えない。並べ替えても記録は入れ替わらない
- `Label`：選んだときに画面の下へ出す名前。空なら「ステージ 1」のように出る
- `Scene`：ステージごとにシーンを分けるときだけ書く。空なら`Game`を開く

`Game`では番号を見て、ステージの中身を並べます。番号は1から数えます。

```csharp
[SerializeField] private StageData[] stages;  // 自分で作ったデータ。StageCatalogと同じ順に並べる

private void Awake()
{
    StageData stage = stages[StageProgress.Number - 1];
}
```

クリアしたら`Game Session Statistics`の`CompleteSession()`を呼びます。次のステージが開きます。
`Game Session Statistics`を外したなら`StageProgress.Clear()`を呼びます。

次のことは自動です。

- 札に番号・クリアの印・最高点が出る。まだ遊べないステージは枠と錠の印だけになる
- 結果の画面に「次のステージ」と「ステージを選ぶ」が出る。「タイトルへ」は隠れる
- ポーズの「タイトルへ戻る」が「ステージを選ぶ」に替わる
- 結果の画面へ進むと、点数がステージごとに残る。渡し方は1つのゲームと同じで、`GameResult.Set(score)`だけでよい

`StageCatalog`では次のことも決めます。

- `Open At Once`：まだクリアしていないステージを、いくつまで遊べるか。
  1なら順番に開く。2にすると、難しいステージを1つ飛ばせる。
  ステージの数より大きくすると、初めから全部遊べる
- `Best`：札に出す記録の名前と見せ方。`Result View`の`Best`と同じにする。
  違うとEditModeのテストが失敗する。記録を残さないなら、両方の`Id`を空にする

使い始めたら、次のものも合わせて直します。

- `Title`の`Best Score`と、`StatisticsCatalog.asset`の`high_score`を消す
- [「最速クリア」](#統計実績の保存)を消す
- 札の見た目は`Prefabs/UI/StageCard.prefab`で変える
- 選ぶ画面に曲を付けるなら、`StageSelect`の`Scene Bgm`に入れる

`Game`から直接Playすると、番号は1になります。クリアしてもステージの記録は残りません。
ほかのステージを試すときは、`Title`か`StageSelect`からPlayします。
`Open At Once`をステージの数より大きくしておくと、後ろのステージもすぐ選べます。試し終えたら戻します。

自分のPlayModeのテストでは、次のようにステージを決めてから開きます。決めないと、いつも1番を調べます。

```csharp
var stages = UnityEditor.AssetDatabase.LoadAssetAtPath<StageCatalog>(
    "Assets/_Project/Data/Features/StageCatalog.asset");
yield return Open(StageProgress.Choose(stages, 3));  // 3番のステージ
yield return WaitForPlay();
```

使わないゲームでは、そのままにしておけます。書き出したゲームには入りません。

### 遊びの画面で空けておく所

次の所にはボタンや案内が出ます。点数や残り時間はここを避けて置きます。
数字は画面が1920×1080のときの長さです。

| 出るもの | 場所 |
| --- | --- |
| 「ポーズ」のボタン | 右から40〜240、上から40〜116。上下は24先まで押せる |
| 操作のヒント・キーの案内・選んだ項目の説明 | 画面の下の帯。下から40〜128 |

`Game`では実績の通知を出しません。遊んでいる所を隠さないためです。
解除した分はためておき、次の画面の右下に3秒ずつ出します。

- 通知の場所：右から120〜720、下から168〜300
- `Game`の中で結果を見せる間だけ出す：`AchievementToastView`の`ShowsHere`を`true`にする
- 遊んでいる間もすぐ出す：`PauseMenu.prefab`の`Shows Here`をオンにする

## 画面の見た目

色・文字・角の丸みは`Assets/_Project/Data/UiThemes/`の設定ファイルにまとめています。
値を変えると全部の画面が変わります。`Game`のカメラの背景の色もここで決まります。
Web版の読み込み中のページも、書き出すと同じ色になります。

`Night`（夜）、`Paper`（紙）、`Pop`（ポップ）の3種類があります。標準は夜です。
題・見出し・ボタン・点数の書体も違います。夜は角ゴシック、紙は明朝、ポップは丸ゴシックです。
`Tools > Unity 2D Template > 画面の見た目`で切り替えます。Play中でも切り替わります。
切り替えたあとにシーンやプレハブを保存すると、文字と絵の色の差分もGitに出ます。
そのまま入れてかまいません。

紙かポップにしたら、`CreditsCatalog.asset`の「使った素材」に書体の行を足します。

- 紙：`Shippori Mincho　Copyright 2021 The Shippori Mincho Project Authors`
- ポップ：`Zen Maru Gothic　Copyright 2021 The Zen Maru Gothic Project Authors`

自分で足した見出しやボタンの文字には`ThemedFont`を付けます。配色の書体になります。

敵やとげには`Danger`（危険）の色を使います。強調の色と見分けが付くように、配色ごとに選んであります。

自分の配色を足すときは次の順に作業します。

1. 3種類のどれかを複製して値を変えます。
2. `Assets/_Project/Resources/UiThemeSettings.asset`の`Theme`へ設定します。
3. EditModeのテストを実行します。背景との明るさの比が4.5未満の文字の色があると失敗します。

ボタンを選んだときと決めたときの音も`UiThemeSettings.asset`に設定します。空にすると鳴りません。

### 共通プレハブ

`Assets/_Project/Prefabs/UI/`にあります。

- `MenuButton`：縦に並べるボタン。選ぶと、文字の幅だけ色が付く。文字が無い右側も480まで押せる
- `BoxButton`：いつも四角が見えるボタン。横に並べるボタンやステージの札に使う
- `SliderRow`：名前・スライダー・数字の行
- `ToggleRow`：名前・スイッチ・オンかオフの文字の行
- `ListRow`：名前と値の札（統計で使う）
- `AchievementRow`：実績の行
- `CreditSection`：クレジットの1区切り
- `ScrollList`：行を並べて、入りきらない分を送れる枠（統計・実績・ステージを選ぶ画面で使う）
- `HelpFooter`：選んだ項目の説明とキーの案内を画面の下に出す1行。
  `Game`に足した窓の説明も自動で出る
- `ChoicePanel`：見出し・文・2つのボタンの窓。[負けたとき](#負けたとき)や強化を選ぶときに出す
- `OneTimeHint`：操作を1行で教えるヒント
- `Gauge`：体力や残り時間のゲージ。コードから`Slider`の`value`を0〜1で変える。
  中の`Fill`の`ThemedColor`に`SetSelectedAmount(1f)`を呼ぶと、危険の色になる。
  ボタンや札の中に置くときは`Changes When Selected`をオフにする。
  オンのままだと、選んだだけで危険の色になる。
  危険の色も使うゲージは、ボタンの中ではなく隣に置く
- `TouchPad`：スマホの画面に出すスティックとボタン
- `FloatingTexts`：ボタンや文字の上に「+100」などを出す
- `ScreenFader`：シーンを替えるときのフェード
- `Background`：`Game`以外の全部の画面に敷いた背景

キーとゲームパッドで操作する画面には、`UiMenu`を1つだけ置きます。
ボタンや行を全部入れた親に付けます。
最初の項目が選ばれて、上下キーで移動できます。端まで行くと反対の端へ回ります。

- 横に並べるときは`HorizontalLayoutGroup`を使います。左右キーで移れます。
- 格子に並べるときは`GridLayoutGroup`の`Constraint`を`Fixed Column Count`にします。
  `Extras.unity`を複製した画面では、「もどる」はいつも画面の下にあります。
  幅200・高さ120の札なら7列3段まで入ります。中の`Gap`を消すと4段まで入ります。
- ボタンの上下の間は24以上空けます。見た目より上下に12ずつ広く押せるためです。
- ボタンの高さは置いたボタンごとに変えます。
  `Extras.unity`を複製した画面だけは`Layout Element`の高さで決まります。
- ボタンに足す絵や文字は、中の`Visual`へ入れます。押すと一緒に縮みます。
  `MenuButton`では文字の横に並びます。好きな場所に置くなら、足した物に`Layout Element`を付けて`Ignore Layout`をオンにします。
  文字は`Visual`の中の`Label`を複製して作ります。
  新しく作った文字は、選んだときに色が変わらず読めなくなります。
- 押せないボタンは`Visual`ごと薄くなります。絵を重ねた札では、下の文字が透けて見えます。
  薄くしないときは`UiSelectableFeel`の`Disabled Alpha`を1にします。
- `Back`に「もどる」のボタンを入れると、EscとゲームパッドのBで押せます。
- 項目を増減したときや、押せるかどうかを変えたときは自動で並び直します。
  選んでいた項目が消えたら、同じ場所に来た項目を選びます。
- 押せない項目は通りません。選んでいた項目が押せなくなったときは、動かすまで選んだままになります。
  続けて押したときに、隣の品物を買ってしまわないためです。
  クイズの「次へ」のように続きを押させるボタンは、出すときにコードで選びます。
  例：`EventSystem.current.SetSelectedGameObject(next.gameObject)`
- 買えない品物のように、押せないときも説明を読ませたいボタンは`Interactable`を切りません。
  代わりに、付いている`UiSelectableFeel`の`LooksLocked`をコードで`true`にします。
  薄く見えるまま選べます。押されたことは届くので、コードで断って`Wrong`の音を鳴らします。
- 入りきらないときは、`Extras.unity`を複製した画面の`Menu`に`ScrollList`を置きます。
  ボタンはその`Content`に並べます。選んだボタンが見える所まで自動で送ります。
  `Menu`の中の`Gap`は消します。残すと一覧の高さが半分になります。
  - 縦に並べる：`Content`の`Spacing`を24にする
  - 格子にする：`Vertical Layout Group`を消して`Grid Layout Group`を付ける。
    幅200の札なら7列まで
  - 文だけを並べる：下のボタンが2つ以上なら`Horizontal Layout Group`で横に並べる。
    縦だと、上下キーで選択も一緒に動く
- 遊んでいる間に出すボタンは`UiMenu`の外に置きます。
  中に置くと、ジャンプなどのキーでも押されてしまいます。
  外のボタンをキーとゲームパッドでも押せるようにするには`UiShortcut`を付けます。
  `Action Name`には`Player/Undo`のように、[操作](#操作)に足した名前を書きます。
  ポーズ中と、窓の後ろに隠れている間は押されません。
- クイズやカードのようにボタンを選ぶ遊びでは、そのボタンも`UiMenu`に入れます。
  矢印キーとゲームパッドで選べるようになります。
  指で遊ぶときは、触る前から1つに色が付いて見えます。
  紛らわしければ、ボタンの`Hides Selection On Touch`をオンにします。

新しく置いた文字や絵には、次のコンポーネントを付けて設定につなぎます。

- `ThemedColor`：色と透け具合
- `ThemedTextSize`：文字の大きさ
- `ThemedCorner`：角の丸み

`ThemedColor`は`Sprite Renderer`・`Tilemap`・`Particle System`にも付けられます。
遊びの絵を白で作って付けると、配色を替えたときに色も一緒に変わります。
ほかの物も配色に合わせるなら、`ThemedCameraColor.cs`を手本にコードを書きます。
配色の色はコードからも読めます。
例：`UiThemeSettings.Current.GetColor(UiColorRole.Accent)`

### 絵を入れる

`Assets/_Project/Art/`に入れます。入れた絵は1枚が1つのスプライトになります。
`Settings/SpriteImport.preset`を変えると、次から入れる絵の設定が変わります。
`Filter Mode`・`Compression`・`Pixels Per Unit`をここで決めておけます。

- 何枚かを1枚に並べた絵：`Sprite Mode`を`Multiple`にして、`Sprite Editor`で分けます。
- ドット絵：`Filter Mode`を`Point (no filter)`に、`Compression`を`None`にします。
- 画面の背景：`Background.prefab`の`Image`に絵を入れて、色を白にします。`Themed Color`のチェックは外します。
  16:9の絵なら、どの形の画面でも端まで埋まります。
  文字が読めるように配色も合わせます。暗い絵には夜かポップ、明るい絵には紙が合います。
- アイコン：`Edit > Project Settings > Player`の`Default Icon`に入れます。

絵の作者と使用条件は[クレジット](#クレジット)に書きます。
買った素材を入れたら、リポジトリを公開しないでください。
そのままの形で配ることを禁じている素材が多いためです。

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
  `HelpFooter`の`Value Hint`は、スライダーかスイッチを選んでいる間だけ前に足されます。
- 案内の文字は自動では変わりません。キーを変えたら`HelpFooter`の文字も直します。
  `HelpFooter.prefab`のほかに、`Title`・`Game`・`Result`にも別の文字が入っています。
  `SettingsMenu.prefab`と`PauseMenu.prefab`の中にもあります。
  ボタンの名前はXbox用です。
- 指で押す所は縦横120以上にします（1920×1080のとき）。足りないとPlayModeのテストが失敗します。
  遊んでいる途中で開く窓は、自分のテストから`AssertFingerSized`を呼んで調べます。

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

名前などを打つ画面を作るときは、次のことに気を付けます。

- ゲームパッドでは文字を打てません。初めから名前を入れておき、「おまかせ」のボタンも置きます。
- PCのブラウザでは、入力欄に日本語を打てません。英数字の名前でも遊べるようにします。
- 入力欄の`Should Activate On Select`をオフにします。
  オンのままだと、上下キーで通っただけで打ち始めます。

## ゲームから使うしくみ

遊びを作る前に、`Game`の`Placeholder`と`GamePlaceholderTests.cs`を消します。
残すとSpaceやゲームパッドのAで、仮のボタンの「クリアする」が押されます。

`Unity2DTemplate.Features`は点数の記録・統計・実績・操作のヒントなどに要ります。

```csharp
using Unity2DTemplate;
using Unity2DTemplate.Features;
```

例の`hitStopSeconds`などは自分のコードに足す`[SerializeField]`の欄です。
数字を直接書かず欄へ出しておくと、遊びながらInspectorで直せます。

### 点数を結果の画面へ渡す

```csharp
GameResult.Set(score);
sceneLoader.LoadScene("Result");
```

終わったことを見せてから移るときは、次のようにします。

```csharp
private IEnumerator Finish()
{
    isFinished = true;         // 遊びの操作を読むのをやめる
    settings.CanOpen = false;  // 移るまでポーズも止める
    finishPanel.Open();        // 「おわり」と書いたパネル。UiPanelFadeを付け、オフにして隠しておく
    yield return new WaitForSeconds(finishSeconds);  // 1.2秒くらい
    GameResult.Set(score);
    sceneLoader.LoadScene("Result");
}
```

- 点数は0から数え上げます。
- 最高点は`high_score`の統計に残り、結果の画面に「最高点」か「新記録」が出ます。
  新記録のときは音も鳴ります。音は`Result View`の`New Record Sound`で変えられます。
- `Title`の`Best Score`にも最高点が出ます。記録が無い間は出ません。
  ほかの統計を出すときは`Statistic Text`の`Id`を変えます。
- 結果の画面は開いてから0.5秒のあいだ何も受け付けません。
  ゲーム中の連打で飛ばさないためです。

記録の残し方は`Result`の`UI Canvas`に付いた`Result View`で変えます。

- 時間を競う：点数の代わりに秒数を渡し、`Best`の`Format`を`Duration`にする
- 手数や時間が少ないほどよい：`Lower Is Better`をオンにする
- 左上の「点数」を変える：`Score Label`の文字を「時間」や「手数」にする
- ステージ別に残す：[ステージを選ぶ画面](#ステージを選ぶ画面)を使うなら自動で分かれる。
  自分で分けるなら統計の ID も渡す。例：`GameResult.Set(score, "stage_1_best")`。
  `Best`の`Id`は空にする。渡し忘れたときに、記録が出ないので気づける。
  渡すIDは`StatisticsCatalog.asset`にも足す。書き間違えてもエラーは出ず、統計の画面に並ばないだけになる
- 残さない：`Best`の`Id`を空にする

同じ記録は統計の画面とタイトルにも出ます。変えたらそちらも合わせます。

- 名前か`Format`を変えた：`StatisticsCatalog.asset`の`high_score`も同じに直す。
  違うとEditModeのテストが失敗する
- 手数のように少ないほどよい記録にした：`Best`と`high_score`の両方で`Dash When Zero`をオンにする。
  記録がまだ無いときに「-」と出る
- 時間の記録にした：「最速クリア」の統計と重なるので、[そちらを消す](#統計実績の保存)
- ステージ別に残すか、何も残さない：`Title`の`Best Score`を消す。
  `StatisticsCatalog.asset`の`high_score`も消す

結果の画面からやり直すと、1つ前のシーンへ戻ります。ステージごとにシーンを分けてもそのまま使えます。
遊びと結果の間に別のシーンを挟むなら、ボタンの`On Click`を`LoadScene`に替えて行き先を書きます。

### 負けたとき

点数を競うゲームでは、負けたときも同じように結果の画面へ進めます。

手数や時間を競うゲームで結果へ進めるなら、`GameResult.Set(0)`を呼びます。
0は記録に残らず、時間の表示は「-」になります。
手数なら`Best`の`Dash When Zero`をオンにすると「-」になります。

ステージのあるゲームでは、`Game`の中に窓を出してその場でやり直せるようにします。

1. `Prefabs/UI/ChoicePanel.prefab`を`Game`の`UI Canvas`に置きます。初めは隠れています。
   並びは`Help Footer`より上にします。下に置くと、画面の下の説明が隠れます。
2. 見出し・文・ボタンの文字を書き替えます。
3. ボタンの`On Click`から`SettingsMenuController`の`Retry`か`LeaveTo`を呼びます。
4. 負けたときに次のように出します。

```csharp
[SerializeField] private SettingsMenuController settings;  // PauseMenuに付いたもの
[SerializeField] private UiPanelFade failPanel;            // 置いたChoicePanel

private IEnumerator Fail()
{
    isFinished = true;         // 遊びの操作を読むのをやめる
    settings.CanOpen = false;  // 窓を閉じるまでポーズも止める
    yield return new WaitForSeconds(failSeconds);  // やられた動きを見せる。1秒くらい
    GameTime.SetPaused(true);  // 後ろの敵なども止める。シーンが替わると動き出す
    failPanel.Open();
}
```

- 窓が開いて0.5秒のあいだは何も受け付けません。遊んでいたときの連打でボタンを押さないためです。
- 選ぶものを増やすときは、`Buttons`の中のボタンを複製します。3つまで入ります。文は2行まで入ります。

### 時間を止める・遅くする

```csharp
if (GameTime.IsPaused) return;     // ポーズ中はゲームの操作を読まない
GameTime.HitStop(hitStopSeconds);  // 当たった瞬間に少し止める。0.05〜0.15秒くらい
GameTime.Speed = slowSpeed;        // 0.5で半分の速さ。シーンが替わると1に戻る
GameTime.SetPaused(true);          // 強化を選ぶ間などに止める。終わったら false にする
```

- 設定・ポーズ・はいといいえの画面は、開いている間だけ自分でゲームを止めます。
- 強化などを選ぶ窓も`ChoicePanel.prefab`で作ります。選んだら`Close()`で閉じて、ゲームを動かします。
  続けて選ばせるときも、1つごとに`Close()`してから`Open()`を呼びます。
  中身だけを替えると、開いたときの0.5秒の待ちが入りません。
- `Time.timeScale`は`GameTime`が書き換えます。
  ほかの所で書き換えると、ポーズと打ち消し合います。

### ゆれと光

```csharp
[SerializeField] private ScreenShake shake;  // Main Cameraに付いたもの
[SerializeField] private ScreenFlash flash;  // PauseMenuの中のScreen Flash

shake.Shake(shakeStrength);                  // 強さは0〜1
flash.Flash(flashColor);                     // 色の透け具合が光の強さになる
```

- 設定の「画面のゆれ」と「光を弱める」は自動で掛かります。
- 自分で作ったゆれには`GameSettings.ShakeStrength`を掛けます。
  光には`GameSettings.FlashScale`を掛けます。
- `ScreenFlash`は1秒に3回までしか光りません。速い点滅で気分が悪くなるのを防ぐためです。
- ボタンや文字はカメラをゆらしても動きません。
  ゆらしたい物を`UI Canvas`の下の1つの親にまとめて、親に`Screen Shake`を付けます。
  `Max Offset`は10くらいにします。`UI Canvas`そのものに付けても動きません。
- カメラで何かを追うときは、Main Cameraではなく親の`Camera Rig`を動かします。
  Main Cameraを動かすと、ゆれが小さくなります。
- `Rigidbody2D`の`Interpolate`は`Interpolate`にします。
  初めの`None`のままだと、追うカメラやスローで動きががたつきます。
- 初めに映る広さは、Main Cameraの`Size`で決めます。
- 画面の形によって映る広さは変わります。16:9より横長なら左右が、縦長なら上下が広く映ります。
  地面と背景は広めに作ります。
  自機を追うカメラを止める端は、今の`orthographicSize`と`aspect`から決めます。
- 遊んでいる途中で寄せたり引いたりするときは、コードから`CameraFitter`の`Size`を変えます。
  カメラの`orthographicSize`を変えても、元の大きさに戻されます。

パズルの盤面などを画面の一部に収めるときは、`Camera Fitter`の`FitTo`を呼びます。
範囲は16:9の画面の左下を0、右上を1として決めます。

```csharp
[SerializeField] private CameraFitter fitter;  // Main Cameraに付いたもの
[SerializeField] private Rect boardArea = new Rect(0.05f, 0.15f, 0.65f, 0.8f);  // 右側を点数に空ける

fitter.FitTo(new Bounds(boardCenter, boardSize), boardArea);
```

### 浮かぶ点数と動きの緩急

```csharp
[SerializeField] private FloatingTexts texts;  // GameのFloating Texts

texts.Show("+100", transform.position);        // ぽんと出て、上へ動いて消える
texts.Show("ミス", transform.position, UiThemeSettings.Current.GetColor(UiColorRole.Danger));

// 0〜1の進み具合を渡すと、ゆっくり止まる動きになる
transform.position = Vector3.Lerp(from, to, Ease.OutCubic(time / seconds));
```

- 同じ所へ続けて出すと、前の文字が上へよけます。
  敵が固まって何度も当たるゲームでは、`Spacing`を0にします。文字が敵の近くに残ります。
- 文字の大きさと縁の太さは`Prefabs/FloatingText.prefab`で変えます。縁の色は配色の背景の色になります。
- 色を渡さないと`Color Role`で決めた色になります。
- `Game`の`Floating Texts`が出す文字はボタンやパネルの後ろに隠れます。
  前に出すときは`Prefabs/UI/FloatingTexts.prefab`を`UI Canvas`に置きます。
  並びはボタンや点数より下、`ChoicePanel`のように重ねて出す窓より上にします。
  `Show`には`button.transform.position`のように、ボタンの位置をそのまま渡します。
  文字の大きさは中の`Label`で変えます。
- `Ease`には`OutCubic`・`InCubic`・`InOutCubic`・`OutBack`があります。

### 操作のヒント

`Prefabs/UI/OneTimeHint.prefab`を`Game`の`UI Canvas`に置きます。
文は20字までの1行です。キーボード・ゲームパッド・指の3つを全部書きます。
書かないと「キーの操作を書く」のような仮の文が出ます。

```csharp
[SerializeField] private OneTimeHint moveHint;

moveHint.Done();  // プレイヤーが動いたときに呼ぶ。次に遊ぶときも出ない
```

- ヒントごとに`Id`を変えます。
- 初めは画面の一番下の中央に出ます。
  自機や、選んだ項目の説明（`Help Text`）と重なるなら`Pos Y`を140に上げます。
- 2つ目からは`Show On Start`をオフにして、教えたいときに`Show()`を呼びます。

### 画面を押して遊ぶ

押している所へ自機を動かすゲームでは、次のようにします。マウスと指のどちらでも動きます。

```csharp
[SerializeField] private Camera view;  // Main Camera

// UpdateかFixedUpdateの中で毎回呼ぶ。指が何本もあれば、最後に触れた指になる
if (UiInput.TryGetHeldPoint(out Vector2 point))
{
    Vector2 goal = view.ScreenToWorldPoint(point);  // Vector2で受けて、奥行きは使わない
}
```

- 「ポーズ」などのボタンの上で押し始めたものは除いてあります。
- 最後に触れた指を離すと、まだ触れている前の指に戻ります。
- 払う操作を作るときは、押し始めた所も受け取ります。触れた所を中心にするスティックも同じです。
  `UiInput.TryGetHeldPoint(out Vector2 point, out Vector2 start)`と書きます。
  `point - start`が、指を動かした向きと長さです。

自分で入力を読むときは、押したフレームにボタンの上かどうかを調べます。

```csharp
if (UiInput.IsPointerOverUi) return;         // マウスか、今触れた指
if (UiInput.IsTouchOverUi(touchId)) return;  // 指を1本ずつ調べるとき
```

#### 画面にスティックとボタンを出す

スマホで動かすゲームでは、`Prefabs/UI/TouchPad.prefab`を`Game`の`UI Canvas`に置きます。
左下にスティック、右下にボタンが出ます。

- 押すとゲームパッドの左スティックとAになります。遊びのコードは`Player`の`Move`や`Jump`を読むだけです。
- 指で遊んでいる間だけ出ます。ポーズなど、`UiMenu`のある画面を開いている間は隠れます。
- ボタンの文字は「ジャンプ」のように、することに変えます。
- 増やすときは`Button`を複製して、`Control Path`でほかのボタンを選びます。使わないほうは消します。
- 点数などは右上か左上に置きます。下の左右は指で隠れます。
- `Attack`は画面のどこを軽く押しても出ます。
  困るなら、`InputSystem_Actions.inputactions`の`Attack`から`Tap`を消します。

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
AudioManager.Instance.PlaySe(clip, volume: hitVolume, pitch: Random.Range(0.95f, 1.05f));
```

よく使う効果音は`Assets/_Project/Audio/Se/`に入っています。
鳴らすスクリプトに`AudioClip`の欄を作り、Inspector で入れます。

| 音 | 鳴らすとき |
| --- | --- |
| `Jump` | 跳ぶ |
| `Place` | 置く、着地する |
| `Bounce` | 壁や床ではね返る |
| `Coin` | コインや点を取る |
| `PowerUp` | 強くなる、回復する |
| `Shoot` | 弾を撃つ |
| `Hit` | 敵に当てる |
| `Damage` | 自分がやられる |
| `Explosion` | 爆発する |
| `Correct`と`Wrong` | 正解とまちがい |
| `Tick` | 残りの秒を数える、1マス動く |
| `Clear`と`GameOver` | クリアと負け |
| `Record` | 新記録。結果の画面で自動で鳴る |

- 大きさはそろえてあります。立て続けに鳴る音は`volume`を下げます。
- 使わない音は残しておいてかまいません。書き出したゲームには入りません。
- 効果音を足したら、Inspector の`Preload Audio Data`をオンにします。
  オフのままだと、初めの1回だけ遅れて鳴ることもあります。
- 効果音を足すときは鳴り始めの前の無音を0.02秒くらいにそろえます。
  素材によっては0.1秒ほど付いていて、動きより遅れて聞こえます。
  無音が全く無いと、Web版では鳴り始めが消えて小さく聞こえます。
- シーンごとの曲は`Scene Bgm`のコンポーネントに入れると流れます。
  `Title`・`Game`・`Result`に置いてあります。
- `Scene Bgm`の無いシーンでは前の曲が続きます。
- ポーズしている間は曲が半分の大きさになります。
- 同じ効果音がいちどに何度も呼ばれたら、2つまで鳴らします。音が割れるのを防ぐためです。
- 音量の設定は`MainAudioMixer`の`BGM`と`SE`に掛かります。
- 曲に合わせて遊ぶゲームでは、曲を自分の`AudioSource`で鳴らします。
  `Output`を`MainAudioMixer`の`BGM`にして、`GameTime.IsPaused`の間は止めます。

### はい・いいえを聞く

どのシーンの`SettingsMenu`の中にも`Confirmation Dialog`があります。`Game`では`PauseMenu`の中です。
新しく置かずに、これをつないで使います。

```csharp
[SerializeField] private ConfirmationDialog dialog;

dialog.Show("記録を消しますか？", "元には戻せません。", GameProfile.DeleteAll);
```

- 出している間はゲームが止まります。
- 初めに選ばれているのは「いいえ」です。
- Esc・Start・ゲームパッドのBは「いいえ」と同じです。
- 本文は2行まで入ります。
- 記録を消すボタンは`Title`か`Extras`に置きます。
  遊んでいる途中に消すと、遊びが持っている状態と遊んだ時間がまた書き込まれます。
  設定の画面に置いたら、`PauseMenu.prefab`ではそのボタンをオフにします。

## 設定とポーズ

| 項目 | 変わるもの | Web版 |
| --- | --- | --- |
| 音楽 | `PlayBgm`で流す曲の音量 | 出る |
| 効果音 | `PlaySe`で鳴らす音の音量 | 出る |
| 画面のゆれ | `ScreenShake`のゆれの強さ | 出る |
| 光を弱める | `ScreenFlash`の光の濃さ | 出る |
| 全画面 | 画面いっぱいの表示と窓の切り替え | 出ない |

- 開いている間はゲームが止まります。
- ポーズは`PauseMenu.prefab`です。`SettingsMenu.prefab`のバリアントなので、設定の行を変えるとポーズも変わります。
  違うのは次の所だけです。
  - 見出し・右上のボタン・「つづける」と、画面の下の案内の文字
  - 「やり直す」と「タイトルへ戻る」を出すこと、最初に選ぶ項目
  - `Pause When Unfocused`、`Resume Delay`、`Shows Here`
- 「つづける」を押すと、画面が見えてから0.3秒おいて動き出します。
  `PauseMenu.prefab`の`Resume Delay`で変えられます。急がないゲームなら0にします。
- 書き出したゲームでは、`Game`からほかの窓へ移ったときもポーズします。
  `PauseMenu.prefab`の`Pause When Unfocused`で変えられます。
- `Game`の中で結果やカウントダウンを見せる間は、ポーズを止められます。
  `SettingsMenuController`の`CanOpen`を`false`にします。ボタンとキーの案内も隠れます。
- ポーズに行き先を足すときは、`PauseMenu.prefab`の`Buttons`へ`BoxButton`を置きます。
  場所は「つづける」の左です。
  `On Click`から`SettingsMenuController`の`LeaveTo`を呼び、シーンの名前を渡します。
  4つ並べるならボタンの文字を短くします。
- ゆれや光の値を変えると、その場で見本が出ます。
- Web版で全画面を出さないのは、開き直すと元に戻るためです。iPhoneでは使えません。

使わない項目は`SettingsMenu.prefab`の`Menu`から行を消します。
曲の無いゲームなら「音楽」、ゆれの無いゲームなら「画面のゆれ」です。
コードとテストは直さなくてかまいません。

項目を足すときは次の順に作業します。
画面に収まる行は5つまでです。すでに5つあるので、使わない行を1つ消してから足します。
6つ以上並べる方法は、このあとにあります。

1. `GameSettings`に値を足します。
2. `SettingsMenuController`に行の欄と、値を変えるメソッドを足します。
   開いたときの表示は`RefreshRows`で合わせます。
3. `SettingsMenu.prefab`の`Menu`に行を置きます。
   `On Value Changed`へ手順2のメソッドをつなぎます。
4. `SettingsItemsTests`の`Rows`に、足した行の名前を並んでいる順で入れます。
   値が変わることを確かめるテストも足します。

6つ以上並べるときは、手順3の前に`SettingsMenu.prefab`を次のように直します。

1. `Menu`の中の`Gap`を消します。
2. `Menu`の一番上に`ScrollList`を置き、その`Content`の`Spacing`を24にします。
3. 行を全部`Content`へ移します。`Buttons`は`Menu`に残します。

選んだ行が見える所まで自動で送ります。指なら行の名前の上を払うと送れます。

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
- 保存は自動です。変わった記録は30秒ごとに書き込みます。Web版では3秒ごとです。
  シーンが替わるとき・ほかの窓へ移ったとき・終了するときにも書き込みます。
- `Game`の`Game Session Statistics`は遊んだ回数と時間を自動で数えます。
  クリアのあるゲームでは、クリアしたらすぐに`CompleteSession()`を呼びます。
  クリアの回数と、そこまでの時間の最速が残ります。
- 次のゲームでは「最速クリア」を使いません。
  `Best Clear Time Statistic Id`を空にして、データの「最速クリア」も消します。
  - ステージのあるゲーム：どのステージの時間か分からない
  - 時間を競うゲーム：結果の画面に残す記録と重なる
  - 決めた時間を生き残るゲーム：いつも同じ時間になる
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
絵が空なら「★」になります。解除すると画面の右下に通知が出ます。
`Game`で解除した分は次の画面で出ます。変え方は[遊びの画面で空けておく所](#遊びの画面で空けておく所)にあります。

### 途中から再開できるようにする

遊んでいる途中の状態は、1つの文字にして残します。画面には出ません。

```csharp
[System.Serializable]
public sealed class RunState
{
    public int stage = 1;
    public int[] cells;
}

// 進むたびに残す
GameProfile.Instance.SetText("run", JsonUtility.ToJson(run));

// 始めるときに読む。まだ無ければ空の文字が返る
string saved = GameProfile.Instance.GetText("run");
RunState run = saved.Length > 0 ? JsonUtility.FromJson<RunState>(saved) : new RunState();

// 終わったら消す
GameProfile.Instance.SetText("run", "");
```

- `JsonUtility`は`Dictionary`と2次元の配列を残せません。`List`か1列の配列にします。
- プレイヤーの名前なども同じ`SetText`で残せます。

途中の状態を残すゲームでは、次の所も変えます。

- ポーズと結果の画面からのやり直し：そのままだと、残した続きや次のステージから始まります。
  そのステージの始めの状態を`SetText`で残してから移るメソッドを作り、ボタンにつなぎます。
  ポーズなら`Retry`を呼んで移ります。結果の画面なら`LoadPreviousScene("Game")`を呼びます。
  遊んだステージの番号は、結果の画面でも読めるように`static`で覚えておきます。
- タイトルの「つづきから」：続きがあるときに、`Start`で`UiMenu`の`First`へ入れます。
  Inspectorで入れただけだと、戻ったときは前に押した「はじめる」が選ばれます。
- 「タイトルへ戻る」の注意の文：「続きから遊べません」と出るので直します。
  `SettingsMenuController`の`Return To Title Warning`にあります。
- 遊んだ回数：シーンを開くたびに1つ増えるので、続きから始めた分も数えます。
  困るなら`Game Session Statistics`の回数のIDを空にして、自分で数えます。
- 最速の時間：続きから始めると、始めた所からの時間になります。
  `Best Clear Time Statistic Id`を空にします。

### IDを公開したあとに変えない

IDを変えると前の記録とつながらなくなります。名前や説明は変えてもかまいません。

## クレジット

`Assets/_Project/Data/Features/CreditsCatalog.asset`を開きます。
見出しと本文を書くと、画面に並びます。
素材を足したら、作者と使用条件もここに書きます。
フォントとこのひな形の行は残してください。
使用条件の文を一緒に配れない所でも、作者が分かるようにするためです。

## 機能を外す

使わないしくみを外すときは、シーンに置いた物・設定の行・操作の割り当てを消します。
フォルダにあるだけのプレハブは残してかまいません。書き出したゲームには入りません。

次の4つを外すときは、表のものを消します。スクリプトは`Scripts/Runtime/Features/`にあります。
`GameResult.cs`だけは1つ上の`Scripts/Runtime/`です。
シーンを消したら`File > Build Profiles`の`Scene List`からも外します。

| 外すもの | シーンとオブジェクト | データとスクリプト | テスト |
| --- | --- | --- | --- |
| 統計の画面 | `Statistics`、`Extras`の`Statistics Button`、`Title`の`Best Score` | `StatisticsCatalog.asset`、名前が`Statistic`で始まる`.cs`（`StatisticDefinition.cs`は残す）、`ListRow.prefab` | `StatisticsTests`、`StatisticsCatalogTests` |
| 実績 | `Achievements`、`Extras`の`Achievements Button`、`SettingsMenu.prefab`の`Achievement Toast`と、一番上に付いた`AchievementToastView` | `AchievementCatalog.asset`、名前が`Achievement`で始まる4つの`.cs`、`AchievementRow.prefab` | `AchievementsTests`、`AchievementCatalogTests` |
| 記録の画面ぜんぶ | 上の2つと`Extras`、`Credits`、`Title`の`Records Button` | 上の2つと`CreditsCatalog.asset`、名前が`Credit`で始まる3つの`.cs`、`CreditSection.prefab` | 上の2つと`RecordScreensTests` |
| 結果の画面 | `Result`、`Game`の`Placeholder` | `GameResult.cs`、`ResultView.cs` | `ResultTests`、`GamePlaceholderTests`、`StageSelectTests` |

- 実績を外したら、`Game Session Statistics`の実績のID2つも空にします。
- クレジットの画面を外したら、フォントとひな形の行をほかの場所に書きます。
- 結果の画面を外すと、最高点は残らなくなります。
  `SetHighestStatistic("high_score", score)`を自分で呼びます。
  呼ばないなら`StatisticsCatalog.asset`の`high_score`と、`Title`の`Best Score`も消します。
- 結果を`Game`の中に出すなら、[負けたとき](#負けたとき)と同じ窓を作ります。
- [ステージを選ぶ画面](#ステージを選ぶ画面)を使うゲームで結果の画面を外すなら、次のように作ります。
  - 記録は`"high_score"`の代わりに`StageProgress.BestId`へ残す。札に出る
  - クリアの窓のボタンに`StageButton`を付け、`Role`を「次のステージへ」にする
  - `CompleteSession()`を呼んでから窓を開く。逆にすると「次のステージ」が出ない

## 日本語フォント

文字は`Assets/_Project/Fonts/`の次のものを使っています。

- `GameFont.asset`：本文と補足。中身は`Noto Sans JP`
- `GameFontBold.asset`：夜の題・見出し・ボタン・点数。中身は`Noto Sans JP`の太字
- `ShipporiMincho.asset`：紙の題・見出し・ボタン・点数
- `ZenMaruGothic.asset`：ポップの題・見出し・ボタン・点数

下の3つに入っているのは英数字・かな・よく使う漢字だけです。無い字は`GameFont.asset`のもので出ます。
題や見出しの書体は、配色の設定ファイルの`Heading Font`と`Heading Material`で決まります。
使っていない配色の書体は、書き出したゲームに入りません。

画面で使った文字だけ、その場で絵を作ります。
増えた絵は保存するときに自動で消すので、Gitの差分には出ません。

別のフォントに替えるときは次の順に作業します。全部の画面が一度に替わります。
どの配色でも、題や見出しは選んだフォントになります。

1. `Assets/_Project/Fonts/`にフォントのファイル（ttfかotf）を入れて選びます。
   太字のファイルもあれば、名前に`Bold`を入れて2つとも選びます。無ければ全部が同じ太さになります。
2. `Tools > Unity 2D Template > 選んだフォントに替える`を押します。
3. PlayModeのテストを流して、`Logs/Screens/`の写真を見ます。
   「□」になった所は、そのフォントに無い文字です。
   前のフォントに戻すときも、2つのファイルを選んで同じメニューを押します。
4. 使わなくなったフォントを消します。
   - `Fonts/`の`NotoSansJP/`・`ShipporiMincho/`・`ZenMaruGothic/`
   - 名前が`ShipporiMincho`と`ZenMaruGothic`で始まる`.asset`と`.mat`
5. 使用条件を新しいフォントのものに替えます。場所は次の3つです。
   - `Assets/StreamingAssets/Licenses/`にあるフォントの文
   - `CreditsCatalog.asset`の「使った素材」
   - `THIRD-PARTY-NOTICES.md`

ゲームに入れて配ってよいフォントかどうかを、替える前に確かめてください。

## 書き出す

`Tools > Unity 2D Template`から選びます。先にシーンを保存しておきます。

- `Web版を書き出す`：`Builds/WebGL/`に出ます。初めは10分ほどかかり、2回目からは短くなります。
- `Windows版を書き出す`：`Builds/Windows/`に、題と同じ名前のフォルダが出ます。
  配るのはそのフォルダだけです。隣にできる`DontShipIt`の付くフォルダは配りません。

終わると、Consoleに「書き出した」と大きさが出ます。`Builds/`はGitに入りません。
入るのは`File > Build Profiles`の`Scene List`でチェックを付けたシーンです。
MacやLinuxへは、同じ窓で行き先を選んで`Build`を押します。
Unityを開かずにコマンドで書き出す方法は[AGENTS.md](../AGENTS.md)にあります。

書き出したあとに、設定ファイルの差分がGitに出ることもあります。
`Settings/`の`UniversalRenderPipelineGlobalSettings.asset`です。
Unityが書き出しのために足したものなので、元に戻してかまいません。

光のにじみ（Bloom）などの後処理は、使わないものを書き出しのときに外します。
使うときは Volume Profile を`Assets/`に作り、その中で強さを0より大きくします。
Main Camera の`Post Processing`もオンにします。
コードだけで足した効果は、書き出したゲームに出ません。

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
  書き出したものをそのまま開くコマンドは[AGENTS.md](../AGENTS.md)の「書き出し」にあります。
- 圧縮はGzipにしてあります。[unityroom](https://unityroom.com/)はこのまま送れます。
- GitHub Pagesのように圧縮の設定を変えられない所もあります。
  その場合は`Player > Publishing Settings`を開きます。
  `Decompression Fallback`をオンにします。
- unityroomのように`Build`の中のファイルだけを送る所もあります。
  そこでは`Fit16x9`のページと使用条件の文が送られません。
  クレジットの画面に、フォントとひな形の行を残してください。
- itch.ioは更新するたびにゲームのURLを替えることがあります。
  統計と実績は残りますが、音量などの設定は元に戻ります。

## 自動テスト

`Window > General > Test Runner`からEditModeとPlayModeを実行します。
新しいゲームを始めた直後と、画面を変えたあとに実行してください。
コマンドで動かす方法は[AGENTS.md](../AGENTS.md)にあります。

- EditMode：つなぎ忘れた欄・行き先の無くなったボタン・読みにくい配色・データの書き間違いを見つける
- PlayMode：全部の画面を仮想のキーボード・マウス・ゲームパッド・タッチで操作する。
  小さすぎるボタンや、画面からはみ出したボタンも見つける

テストの間の記録は別の場所に置き、1件ごとに空から始めます。遊んだ記録は変わりません。
全部通ると、Consoleに「読めない形の記録があったので使わない」の警告が1件残ります。
読めない記録をわざと渡すテストが出すもので、問題はありません。

PlayModeを実行すると、全部の画面の写真が`Logs/Screens/`に残ります。
横と縦の比は16:9・21:9・4:3の3つです。文字の重なりは写真を見て確かめてください。
自分のテストの途中でも撮れます。ボタンが画面に収まっているかも一緒に調べます。

```csharp
yield return TakePictures("stage1", AssertOnScreen);
```

遊びを通しで流すテストでは、初めに1コマの長さを決めます。
パソコンの速さが変わっても同じ動きになり、待つ時間も短くなります。テストが終わると元へ戻ります。

```csharp
Time.captureDeltaTime = 1f / 60f;
```

`Game`の`Placeholder`を消したら、`GamePlaceholderTests.cs`も消します。
代わりに自分のゲームのテストを書いてください。PlayModeのテストは`ScreenTestBase`を継ぎます。
テストから触る値は`internal`にします。`public`にしなくてもテストから見えます。

消した機能のテストは、自分で飛びます（Skipped）。失敗ではないので直しません。

Inspectorでつなぐ欄を空のままにするときは、コードの`Tooltip`に「空でもよい」と書きます。
書いていない欄が空だとテストが失敗します。
Scene Listのシーン・そこから生成するプレハブ・データの3つを調べます。
シーンやほかのプレハブに置いたものとバリアントの元は、使う側だけを調べます。

作品に合わせて画面を変えると、テストが失敗することもあります。
そのときに直してよい所は次のとおりです。失敗しなければ直しません。

| 変えたもの | 直すファイル |
| --- | --- |
| 遊びのシーンの名前 | `ScreenTestBase`の`GameScene` |
| 遊びの初めに出す、難しさなどを選ぶ窓 | `ScreenTestBase`の`WaitForPlay` |
| 起動して最初に開くシーン | `TemplateSceneConfigurationTests` |
| 設定に足した項目 | `SettingsItemsTests` |
| ポーズのキー | `PauseTests`、`TitleAndSettingsTests`、`GamepadTests` |
| タイトルのボタンの並びと、「はじめる」の行き先 | `TitleAndSettingsTests` |
| タイトルの「設定」を外した | 上のほかに`GamepadTests`、`SoundTests`、`UiMenuTests` |
| 「記録」の行き先と、`Extras`の画面 | `RecordScreensTests` |
| ポーズの「やり直す」と「タイトルへ戻る」 | `PauseTests`、`TouchTests`、`GamepadTests` |
| 結果の画面 | `ResultTests` |
| 画面の下の案内 | `HelpFooterTests` |
