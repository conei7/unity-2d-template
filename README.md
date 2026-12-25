# Unity 2D Template

Unityで2Dゲームを作り始めるためのひな形です。
Unityの標準の2Dテンプレートは空のシーンだけです。
このひな形にはメニュー・ポーズ・設定・保存が最初から入っています。
AIにゲームを作らせるときに渡す決まりも[AGENTS.md](AGENTS.md)に入れました。

![タイトルを3種類の配色で並べたもの、ステージを選ぶ画面、ポーズ、結果の画面](docs/images/screens.png)

- タイトル・ゲーム・結果・記録・クレジットの画面がつながっている
- ポーズの画面から、やり直しとタイトルへ戻るを選べる
- 点数が結果の画面に出て、最高点が残る。タイトルにも最高点が出る
- 音量や画面のゆれなどを設定できる。値は次に開いたときも残る
- 統計と実績はデータに足すだけで画面に並び、自動で保存される
- キーボード・マウス・ゲームパッド・タッチで全画面を操作できる
- 文言は日本語で、日本語フォントを同梱している
- 色や文字の大きさは設定ファイル1つで変えられる。3種類の配色が付いていて、題や見出しの書体も変わる
- フォントを替えると全部の画面の文字が一度に替わる
- ヒットストップ・画面のゆれ・浮かぶ点数・ゲージをすぐ使える
- 跳ぶ・取る・当たる・クリアなどの効果音が15個入っている
- 操作のヒントと、負けたときにやり直す窓も置くだけで使える
- ステージを選ぶ画面を、メニュー1つで使い始められる
- スマホの画面にスティックとボタンを出せる
- メニューかコマンド1つで、WindowsとWebに書き出せる
- 画面と操作を確かめるテストが200件以上ある

遊びの中身は入っていません。`Game`シーンに自分で作ります。
次のものも無いので、要るときは自分で足してください。

- 曲
- ほかの言葉への切り替え
- キー割り当ての変更
- 複数のセーブ
- 名前などの文字を打つ画面
- 縦長の画面（横長の16:9で作ってある）

*A Unity 6 starter project for 2D games with a Japanese UI. It includes title, pause, settings, result, statistics, achievements and credits screens, all usable with keyboard, mouse, gamepad and touch. Rules for AI coding agents are in [AGENTS.md](AGENTS.md) (Japanese). MIT licensed.*

## 動作環境

- Unity `6000.6.9f1`。`6.7 LTS`ではまだ確かめていません。`6.3`などの古い版には対応していません。
- Windowsで確かめています。Macではまだ確かめていません。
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
  環境変数`DISABLE_TELEMETRY`を`true`にして、PCを再起動すると止まります。
- 書き出したゲームには入りません。

## 新しいゲームを始める

AIに作らせるなら、手順2のあとは[AIに作らせるとき](#aiに作らせるとき)へ進みます。
残りの手順はAIが進めます。

1. GitHubの「Use this template」で自分のリポジトリを作り、手元に複製します。
2. Unity Hubでリポジトリのフォルダを開きます。初めは読み込みに数分かかります。
3. `Edit > Project Settings > Player`を開きます。
   Product NameとCompany Nameを作品用に変えます。
   記録の保存場所はこの2つで決まります。
4. [テスト](docs/GUIDE.md#自動テスト)を通します。
   次に[Title.unity](Assets/_Project/Scenes/Title.unity)からPlayして一通りの画面を見ます。
5. 仮の文字を替えます。
   - `Title`シーンの`Scene Title`にある「ゲームの名前」
   - `Data/Features/CreditsCatalog.asset`にある「名前を書く」
6. [画面の見た目](docs/GUIDE.md#画面の見た目)を選び、`Game`シーンに遊びを作ります。
7. 使わない機能は[機能を外す](docs/GUIDE.md#機能を外す)の表のとおりに消します。
8. 公開する前に、手順3と同じ所の`Default Icon`を作品の絵に変えます。
9. `LICENSE`を作品の公開のしかたに合わせて差し替えます。
   ひな形と素材の使用条件を書いた次の2つは残します。
   - `Assets/StreamingAssets/Licenses/`
   - `THIRD-PARTY-NOTICES.md`
10. 最後に、この`README.md`と`docs/images/`の絵を作品のものに丸ごと替えます。
    使い方の説明は[docs/GUIDE.md](docs/GUIDE.md)に残ります。
    `docs/status.md`は作業の進み具合を書くメモです。使わないなら消します。

- Product NameかCompany Nameを公開したあとに変えると、それまでの記録は引き継がれません。
- フォルダごと写すときは`Library`を除きます。`origin`も自分のリポジトリに変えます。
- あとからひな形に入った直しは、作ったゲームには届きません。
  要るものはコミットの一覧を見て写します。ゲームを作り始めた日よりあとのものだけを見れば足ります。
- 買った素材を入れたら、リポジトリを公開しないでください。
  多くの素材は、そのままの形で配ることを禁じています。

### AIに作らせるとき

[AIをつなぐ](docs/GUIDE.md#aiをつなぐ)の手順でつなぎます。最初の頼み方の例です。

> 落ちてくる星を集める30秒のゲームをGameシーンに作って。点数を結果の画面に出して、最高点を残して。終わったらテストを通して。

AIは[AGENTS.md](AGENTS.md)の決まりに従って、出来ている画面としくみの上に遊びを作ります。
テストのあとに残る画面の写真を見て、出来ばえを確かめてください。

## くわしい使い方

[docs/GUIDE.md](docs/GUIDE.md)にまとめています。

- シーンのつながりとフォルダ構成
- 操作の割り当て
- 点数・音・ゆれ・ヒントなどをゲームから呼ぶ方法
- 配色の変え方
- 設定・統計・実績・クレジットの足し方と外し方
- WindowsとWebの書き出し方

## 使用条件

このひな形のコードと画面は[MIT License](LICENSE)です。作ったゲームは公開や販売ができます。
同梱しているフォント・音・Unityの素材は条件が違います。
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)を見てください。

ひな形とフォントの使用条件の文は、書き出したゲームに自動で入ります。
場所は`StreamingAssets/Licenses/`です。消さずに配ってください。
この文を一緒に送れない投稿サイトもあります。クレジットの画面にある、ひな形とフォントの行も残してください。
