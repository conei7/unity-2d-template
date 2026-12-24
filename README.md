# Unity 2D Template

Unityで2Dゲームを作り始めるためのひな形です。
タイトルから結果までの画面と、どのゲームでも要る機能が出来ています。
AIにゲームを作らせるときに渡す決まりも[AGENTS.md](AGENTS.md)に入れました。

![タイトル、設定、統計、実績の画面](docs/images/screens.png)

- タイトル、ゲーム、結果、記録、クレジットの画面がつながっている
- 音量、画面のゆれ、光、全画面を設定できる。値は次に開いたときも残る
- 統計と実績はデータに足すだけで画面に並び、自動で保存される
- キーボード・マウス・ゲームパッド・タッチで全画面を操作できる
- 文言は日本語で、日本語フォントを同梱している
- 色や文字の大きさは設定ファイル1つで変えられる。3種類の配色が付いている
- WindowsとWebGLに書き出せる
- 画面と操作を確かめるテストが66件ある

遊びの中身は入っていません。`Game`シーンに自分で作ります。
文言を切り替える仕組みも無いので、英語版を作るときは自分で足してください。

*A Unity 6 starter project for 2D games with a Japanese UI. It includes title, pause, settings, result, statistics, achievements and credits screens, all usable with keyboard, mouse, gamepad and touch. Rules for AI coding agents are in [AGENTS.md](AGENTS.md) (Japanese). MIT licensed.*

## 動作環境

- Unity `6000.6.9f1`
- Universal Render Pipeline（2D Renderer）
- Input System
- TextMesh Pro
- Git（最初に開いたとき、Unityが下のパッケージを取り寄せるのに使います）
- [MCP for Unity](https://github.com/CoplayDev/unity-mcp) `v10.3.0`

MCP for Unityは、AIがUnity Editorを操作するためのパッケージです。
AIを使わないなら`Packages/manifest.json`の`com.coplaydev.unity-mcp`の行を消せます。
その場合はGitも要りません。

## 新しいゲームを始める

1. GitHubの「Use this template」で自分のリポジトリを作り、手元に複製します。
2. Unity Hubでリポジトリ直下を開きます。
3. [Title.unity](Assets/_Project/Scenes/Title.unity)を開き、Playして一通りの画面を確認します。
4. Player SettingsのCompany Name、Product Name、Package Nameを変更します。
5. [画面の見た目](#画面の見た目)を選び、色や文字の大きさを作品に合わせます。
6. `Title`、`Game`、`Result`の仮テキストとゲーム部分を作品用に置き換えます。
7. 不要な任意機能は、後述の「機能を外す」を参考に削除します。

`Library`、`Temp`、`Logs`、`UserSettings`などの生成フォルダは
Gitで管理しません。

### AIに作らせるとき

Claude CodeやCodexなどでこのフォルダを開くと、[AGENTS.md](AGENTS.md)の決まりを読みます。
AIがUnity Editorを操作するには、MCP for Unityの説明に従って接続してください。
最初の頼み方の例です。

> AGENTS.mdを読んで、落ちてくる星を集める30秒のゲームをGameシーンに作って。点数を結果の画面に出して、最高点を統計に残して。終わったらテストを通して。

### 複製時のチェックリスト

- ゲームごとに別のリポジトリを作り、このテンプレートの`main`または安定版タグから開始する
- Unityを閉じた状態で複製し、`Library`、`Temp`、`Logs`、`UserSettings`を持ち込まない
- リポジトリのフォルダ名を作品ごとに一意にする
- Player SettingsのCompany Name、Product Name、Package Nameを作品用に変更する
- READMEのタイトルと概要を作品用に変更する
- `docs/status.md`はこのひな形の作業メモなので、消すか作品用に書き直す
- `LICENSE`を作品の公開のしかたに合わせて差し替える
- ひな形の著作権表示は消さず、`THIRD-PARTY-NOTICES.md`などへ移す
- 最初のゲーム実装前にTest Runnerのテストを通し、TitleシーンをPlayして確かめる

複製後は元テンプレートの`origin`へ誤ってpushしないよう、
新しいゲーム用リポジトリを`origin`に設定してから作業を始めます。

## フォルダ構成

```text
Assets/
├─ TextMesh Pro/       # TMP Essential Resources
└─ _Project/
   ├─ Art/             # Sprite、Animationなど
   ├─ Audio/           # BGM、SE、AudioMixer
   ├─ Data/            # ScriptableObjectのゲームデータ
   ├─ Prefabs/         # 共通Prefab（ボタンや行はUI/）
   ├─ Resources/       # Noto Sans JPなどの共有アセット
   ├─ Scenes/          # 基本フローと任意機能のScene
   ├─ Scripts/
   │  ├─ Runtime/      # ゲーム実行時のコード
   │  └─ Editor/       # Editor専用コード
   ├─ Settings/        # URP、Input System設定
   └─ Tests/
```

ゲーム固有のアセットも、原則として `Assets/_Project/` 以下へ追加します。

## シーン構成

```text
Title ──> Game ──> Result ──> Title
  │
  └──> Extras
         ├──> Credits
         ├──> Statistics
         ├──> Achievements
         └──> Gallery
```

- `Title`：ゲーム開始、記録（`Extras`）、設定、終了
- `Game`：ゲーム本編の差し替え先
- `Result`：結果の画面。スコアの数字は仮の値なので作品に合わせて差し替える
- `Extras`：記録の画面。統計などの任意機能へ移動する
- `Credits`：クレジット
- `Statistics`：統計
- `Achievements`：実績
- `Gallery`：画像・音声ギャラリー

遷移先はBuild Settingsの番号ではなく、
`SceneLoader.LoadScene(string)`へシーン名を明示して指定します。
新しいシーンを追加した場合は、Build Settingsにも忘れず追加してください。

## 画面の見た目

色・文字の大きさ・角の丸みは`Assets/_Project/Data/UiThemes/`の設定ファイルにまとめています。
値を変えると、この設定につないだ画面がすべて変わります。
タイトルから確認ダイアログまで、すべての画面がつながっています。

`Night`（夜）、`Paper`（紙）、`Pop`（ポップ）の3種類があります。標準は夜です。
`Tools > Unity 2D Template > 画面の見た目`で切り替えます。Play中でも切り替わります。

自分の配色を足すときは次の順に作業します。

1. 3種類のどれかを複製して値を変えます。
2. `Assets/_Project/Resources/UiThemeSettings.asset`の`Theme`へ設定します。
3. EditModeのテストを実行します。文字と背景の明るさの比が4.5未満だと失敗します。

ボタンの音は`UiThemeSettings.asset`に設定します。空のままなら鳴りません。

### 共通プレハブ

`Assets/_Project/Prefabs/UI/`にあります。

- `MenuButton`：ボタン
- `SliderRow`：名前・スライダー・数字の行
- `ToggleRow`：名前・スイッチ・オンかオフの文字の行
- `ListRow`：名前と値だけの行（統計で使う）
- `AchievementRow`：実績の行
- `CreditSection`：クレジットの1区切り
- `GalleryRow`：ギャラリーの行
- `ScrollList`：行を並べて、入りきらない分を送れる枠（統計と実績で使う）
- `HelpFooter`：選んだ項目の説明とキーの案内を画面の下に出す1行
- `ScreenFader`：シーンを替えるときのフェード

ボタンや行を並べた親に`UiMenu`を付けると、最初の項目が選ばれます。
上下キーで移動でき、端まで行くと反対の端へ回ります。
`HorizontalLayoutGroup`で横に並べた項目どうしは左右キーで移ります。
`Back`に「もどる」のボタンを入れると、ゲームパッドのBで押せます。
項目を増減したときや押せるかどうかを変えたときは`UiMenu.Rebuild()`を呼びます。

新しく置いた文字や絵には、次のコンポーネントを付けて設定につなぎます。

- `ThemedColor`：色と透け具合
- `ThemedTextSize`：文字の大きさ
- `ThemedCorner`：角の丸み

文字のマテリアルには`NotoSansJP-UI`を選びます。元の書体が細いので線を太めにしてあります。

## 操作

どの画面もキーボード、マウス、ゲームパッド、タッチのどれでも操作できます。

| 操作 | キーボード | ゲームパッド | タッチ |
| --- | --- | --- | --- |
| 選ぶ | 矢印キー・WASD | 十字ボタン・スティック | 項目に触る |
| 決める | Enter | A | 項目に触る |
| 前の画面へ戻る | 「もどる」を選ぶ | B | 「もどる」に触る |
| ポーズ・設定 | Esc | Start | 右上のボタン |
| 値を変える | 左右キー（スイッチはEnterも可） | 左右（スイッチはAも可） | つまみを動かす・行に触る |
| 長い一覧を送る | 上下キー | 十字ボタン・スティック | 指で送る |

- タイトルと結果の画面には前の画面がないので、Bを押しても何も起きません。
- ポーズのキーとボタンは`SettingsMenu.prefab`の`Pause Action`で変えます。ほかの操作はInput System付属の設定を使っています。
- 画面の右下に出るキーの案内は、最後に使った道具に合わせて替わります。タッチのときは出ません。
- ゲームパッド用の案内は`HelpFooter`の`Gamepad Hint`に書きます。ボタンの名前はXbox用です。
- 指で押す所は縦横120以上にします（1920×1080のとき）。足りないとPlayModeのテストが失敗します。

## 新しいシーンを作る

共通機能が必要なシーンには、次のPrefabを追加します。

- `AudioManager.prefab`
- `GameProfile.prefab`
- `SettingsMenu.prefab`

さらにuGUIを使うシーンには、`EventSystem`と
`InputSystemUIInputModule`を配置します。
`AudioManager`と`GameProfile`はシーンをまたいで残り、
重複したインスタンスは自身を破棄します。

## シーン遷移

遷移ボタンのOn Clickへ、シーン内の`SceneLoader`と
`LoadScene(string)`を登録します。引数には遷移先のシーン名を入れます。

```csharp
sceneLoader.LoadScene("Game");
```

`Title`に置いた`ScreenFader`は全シーンに残り、`SceneLoader`の移動をフェードでつなぎます。
`Title`を通らずに途中のシーンからPlayしたときは、フェードなしで切り替わります。

Titleの終了ボタンは確認後に`Application.Quit()`を呼びます。
Unity Editorでは終了せず、ビルドしたゲームで動作します。

## 設定画面と音声

どのシーンでも`Esc`かゲームパッドのStartで設定画面を開閉できます。
タイトルでは「設定」、ほかのシーンでは右上のボタンからも開けます。右上のボタンは`SettingsMenu`に入っています。
「タイトルへ戻る」はタイトル画面では隠れます。
設定画面を開いている間は`Time.timeScale`が0になります。

`Game`では同じ画面をポーズとして使います。見出し、ボタン、キーの案内の文字だけをシーンの側で変えています。
ゲーム用のシーンを増やすときは、`Game`の`SettingsMenu`を複製すると同じ文字になります。

`AudioManager`はBGMとSEの再生、AudioMixerの音量、音量設定の保存を担当します。

```csharp
AudioManager.Instance.PlayBgm(bgmClip);
AudioManager.Instance.StopBgm();
AudioManager.Instance.PlaySe(seClip);
```

音量は`MainAudioMixer`の`BGM`・`SE`グループへ反映され、
`PlayerPrefs`へ保存されます。

### 設定の項目

| 項目 | 変わるもの | Web版 |
| --- | --- | --- |
| 音楽・効果音 | `AudioManager`で鳴らす音 | 出る |
| 画面のゆれ | `ScreenShake`のゆれの強さ | 出る |
| 光を弱める | `ScreenFlash`の光の濃さ | 出る |
| 全画面 | 画面いっぱいの表示と窓の切り替え | 出ない |

- 値は設定を閉じたときに`PlayerPrefs`へ保存されます。前の版で保存した音量もそのまま読みます。
- 全画面はUnityが覚えるので、次に開いたときも同じ大きさになります。
- Web版では全画面を出しません。開き直すと必ず元に戻るうえ、iPhoneでは使えないためです。
- 画面のゆれと光は、値を変えるとその場で見本が出ます。
- `SettingsMenu.prefab`の行は5つまで画面に収まります。

ゲームの中では次のように使います。強さの設定は自動で掛かります。

```csharp
[SerializeField] private ScreenShake shake;  // Main Cameraに付いたもの
[SerializeField] private ScreenFlash flash;  // SettingsMenuのScreen Flash

shake.Shake(0.5f);                           // 強さは0〜1
flash.Flash(new Color(1f, 1f, 1f, 0.5f));    // 透け具合が光の強さになる
```

- `ScreenShake`は`Game`シーンのMain Cameraに付けてあります。ゲーム用のシーンを増やしたら同じように付けます。
- `ScreenFlash`は1秒に3回までしか光りません。速い点滅で気分が悪くなるのを防ぐためです。
- 自分で作った演出にも同じ設定を使えます。ゆれには`GameSettings.ShakeStrength`、光には`GameSettings.FlashScale`を掛けます。

項目を足すときは、まず`GameSettings`に値を足します。
次に`SettingsMenu.prefab`の`Menu`へ行を置き、`SettingsMenuController`につなぎます。

## はい／いいえ確認ダイアログ

`ConfirmationDialog.prefab`は、タイトル、本文、「はい」「いいえ」を持つ
共通Prefabです。使用するシーンのCanvasへ配置して参照を渡します。

```csharp
confirmationDialog.Show(
    "セーブデータを削除しますか？",
    "この操作は取り消せません。",
    DeleteSaveData);
```

- コールバックは一度だけ実行されます。
- 初期選択は安全側の「いいえ」です。
- `SettingsMenu.prefab`にはあらかじめ組み込み済みです。
- Settings Menuから表示した場合は、`Esc`かStartでもキャンセルできます。
- ゲームパッドのBは「いいえ」と同じです。
- 本文は2行まで入ります。

## 統計・実績・ギャラリーの保存

`GameProfile`が、シーンをまたぐ統計値と解除状態を管理します。

```csharp
GameProfile.Instance.AddStatistic("enemies_defeated", 1);
GameProfile.Instance.SetHighestStatistic("high_score", score);
GameProfile.Instance.SetLowestPositiveStatistic("best_time_seconds", clearTime);
GameProfile.Instance.UnlockAchievement("first_clear");
GameProfile.Instance.UnlockGalleryEntry("ending_art");
```

データは`Application.persistentDataPath`へバージョン付きJSONとして保存します。
一時ファイルとバックアップを使用し、WebGLではPlayerPrefsバックアップを
主な保存先として使用します。

### 統計を追加する

1. `Assets/_Project/Data/Features/StatisticsCatalog.asset`を開きます。
2. 一意で変更しない文字列ID、表示名、表示形式を追加します。
3. ゲーム中の必要なタイミングで`GameProfile`の記録APIを呼びます。

行はデータから自動で並びます。シーンを直す必要はありません。
6行を超えた分はクレジットと同じ操作で送れます。

表示形式は整数、小数、時間から選択できます。

### 実績を追加する

1. `Assets/_Project/Data/Features/AchievementCatalog.asset`を開きます。
2. 一意で変更しない文字列ID、タイトル、説明、アイコンを追加します。
3. 達成条件を満たした場所で`UnlockAchievement(id)`を呼びます。

行は統計と同じくデータから自動で並びます。4行を超えた分は送って見ます。

実績解除時は`SettingsMenu.prefab`内のトーストが表示されます。

### ギャラリーを追加する

1. `Assets/_Project/Data/Features/GalleryCatalog.asset`を開きます。
2. ID、タイトル、制作者、説明、画像、音声を設定します。
3. 最初から表示する項目は`Unlocked By Default`を有効にします。
4. 条件付き項目は`UnlockGalleryEntry(id)`で解除します。
5. 項目数が増えた場合は、`Gallery`シーンの`Menu`でSlotを複製して配列へ登録します。
   4件まで画面に収まります。

画像表示と音声再生は同じ項目に設定できます。ギャラリー音声はSEの
AudioMixerグループへ出力されます。

## クレジットを編集する

`Assets/_Project/Data/Features/CreditsCatalog.asset`で、
セクション名と本文を編集します。画面に入りきらない分は、上下キー、ゲームパッド、マウスのホイール、指で送れます。
フォントのライセンス表記を消す場合は、
使用しているフォントのライセンス条件を先に確認してください。

## UIを増やすとき

統計・実績・クレジットの行はデータから自動で作られます。
ギャラリーだけは、Unity Editor上で既存のSlotを複製し、
Controllerのシリアライズ配列へ追加してください。

## 機能を外す

任意機能を使用しない場合は、次の順番で外します。

1. 統計を使わない場合は、`Game`シーンの`Game Session Statistics`と、
   それを呼ぶButtonの永続On Clickリスナーをセットで削除します。
2. `Extras`シーンから対象機能のボタンを削除します。
3. 対象の機能シーンをBuild Settingsから外します。
4. 対象シーンとCatalogを削除します。
5. 他から参照されていなければ、対応するControllerスクリプトを削除します。

統計・実績・ギャラリーのいずれかを使用する場合は、
`GameProfile`と保存関連スクリプトを残してください。

## 日本語フォント

`NotoSansJP-Dynamic`をTextMesh Proのデフォルトフォントに設定しています。
Dynamic・Multi Atlas構成のため、日本語全文字のSDF Atlasを
あらかじめ保持せず、必要な文字だけを実行時に生成します。

EditorでPlayしたときに生成された文字Atlasは、Play終了後に自動で消去します。
これにより、動的キャッシュによる巨大なGit差分が残るのを防ぎます。
必要なら`Tools > Unity 2D Template > Clear Dynamic Font Data`から手動消去できます。

フォントはSIL Open Font Licenseです。ライセンスは
`Assets/_Project/Resources/Fonts/NotoSansJP/OFL.txt`を参照してください。

## ブラウザ版（WebGL）

`Assets/WebGLTemplates/Fit16x9`を使って書き出します。最初から選んであります。

- 狭い枠でも16:9のまま縮むので、画面の端が切れません。
- スマホを縦に持つとボタンが小さくなるので、横向きをすすめる1行を画面の下に出します。
- 記録の保存場所をProduct Nameで分けます。同じサイトに置いた別のゲームの記録を消しません。
- 公開したあとにProduct NameかURLを変えると、それまでの記録は引き継がれません。
- タイトルの「終了」は表示しません。ゲームの側からブラウザを閉じられないためです。

ひな形のまま書き出すと、どの作品も同じ保存場所になります。複製したら先にProduct Nameを変えてください。

## 自動テスト

`Assets/_Project/Tests/`にテンプレートのスモークテストがあります。

- EditMode：Build Settingsの基本シーンと、シーン内のMissing Scriptを確認する
- EditMode：配色ごとに文字と背景の明るさの比を測る
- EditMode：全シーンと共通Prefabの文字が見た目の設定につながっているかを確認する
- EditMode：統計と実績のデータに、IDの重なりや名前の抜けが無いかを確認する
- PlayMode：Build Settingsで有効な全シーンを実際に順番にロードする
- PlayMode：すべての画面を仮想のキーボード、マウス、ゲームパッド、タッチで操作する
- PlayMode：設定の項目で画面が変わることと、保存した値を読み直せることを確かめる
- PlayMode：指で押す所の大きさと、押す所どうしが重なっていないかを確かめる

Unityの`Window > General > Test Runner`からEditMode、PlayModeを実行できます。
テンプレートを複製した直後と、共通シーンやPrefabを変更した後に実行してください。

## 使用条件

このひな形のコードと画面は[MIT License](LICENSE)です。作ったゲームは無料でも有料でも公開できます。
同梱しているフォントとUnityの素材は条件が違います。[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)を見てください。
