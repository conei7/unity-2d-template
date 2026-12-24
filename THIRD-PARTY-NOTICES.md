# 同梱しているほかの人の素材

このリポジトリの[LICENSE](LICENSE)（MIT）は下の表のファイルには当てはまりません。
それぞれの使用条件に従ってください。

| 素材 | 場所 | 使用条件 |
| --- | --- | --- |
| Noto Sans JP（太さを500に固定したもの） | `Assets/_Project/Resources/Fonts/NotoSansJP/` | SIL Open Font License 1.1（同じ場所の`OFL.txt`） |
| Interface Sounds（Kenney）の2つの音 | `Assets/_Project/Audio/UI/` | CC0 1.0（同じ場所の`License.txt`） |
| TextMesh Proの基本素材 | `Assets/TextMesh Pro/` | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |
| Unityの2D用ひな形の設定 | `Assets/_Project/Settings/`と`ProjectSettings/` | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |

著作権表示は次のとおりです。

- Noto Sans JP: Copyright 2014-2021 Adobe (http://www.adobe.com/), with Reserved Font Name 'Source'
- TextMesh Pro: uGUI copyright © 2015 Unity Technologies
- Unityの2D用ひな形: com.unity.template.universal-2d copyright © 2021 Unity Technologies

Web版のページ（`Assets/WebGLTemplates/Fit16x9/`）は、読み込みの部分をUnityの標準のページから写しています。

## ゲームを配るとき

- フォントはゲームに入れて配布や販売ができます。フォントだけを売ることはできません。
- フォントの使用条件の文はゲームにも付けます。
  `Assets/StreamingAssets/Licenses/`に入れてあるので、書き出すと自動で付きます。
- 音はクレジットに書かなくても使えます。
- Unityの素材は、Unityで作るものにだけ使えます。

## Unityが取り寄せるもの

Unityのパッケージと MCP for Unity はこのリポジトリに入っていません。初めて開くとUnityが取り寄せます。

MCP for Unity を入れたままWindows版を書き出すと、次の2つがゲームに入ります。どちらも MIT License です。

- `MCPForUnity.Runtime.dll`
- `Newtonsoft.Json.dll`

ゲームには要らないものです。配る前に`Packages/manifest.json`から`com.coplaydev.unity-mcp`の行を消すと入りません。
