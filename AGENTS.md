# AI に渡す作業の決まり

このリポジトリは Unity の2Dゲームのひな形です。タイトルから結果までの画面と、設定・保存・音は出来ています。
AI は`Game`シーンに遊びを作り、ほかの画面を作品に合わせます。
使い方の詳しい説明は[README.md](README.md)にあります。必要な節だけ読んでください。

## 最初にすること

1. `ProjectSettings/ProjectVersion.txt`と同じ版の Unity で開く。
2. 作る遊びを1〜3文にまとめ、人に確かめる。
3. Product Name と Company Name を作品用に変える。Web版の記録の保存場所は Product Name で決まる。
4. EditMode と PlayMode のテストを1回通し、始める前の状態に問題が無いことを確かめる。

## すでにあるもの

同じ働きのものを新しく作らず、次を使います。
名前空間は`Unity2DTemplate`です。`GameProfile`と記録の画面だけは`Unity2DTemplate.Features`にあります。
`Instance`の無いものは Inspector でつないで呼びます。シーンかプレハブに置いてあります。

| したいこと | 使うもの |
| --- | --- |
| 画面を移る | `SceneLoader`の`LoadScene("Game")` |
| 音を鳴らす | `AudioManager.Instance.PlayBgm(clip)`、`PlaySe(clip)` |
| 画面をゆらす | Main Camera の`ScreenShake`の`Shake(0.5f)` |
| 画面を光らせる | `SettingsMenu`の中の`ScreenFlash`の`Flash(color)` |
| 統計を記録する | `GameProfile.Instance.AddStatistic(id, 1)`、`SetHighestStatistic(id, score)` |
| 実績を解除する | `GameProfile.Instance.UnlockAchievement(id)` |
| はい・いいえを聞く | `ConfirmationDialog`の`Show(title, body, onYes)` |
| ポーズと設定 | `SettingsMenu.prefab`（開いている間は`Time.timeScale`が0） |
| ボタンや行を置く | `Assets/_Project/Prefabs/UI/`のプレハブ |

統計・実績・クレジットの中身は`Assets/_Project/Data/Features/`のデータに足します。行は自動で増えます。

## 守ること

- シーン・プレハブ・アセットのファイルを文字として書き換えない。Unity Editor か MCP for Unity で編集して保存する。
- `.meta`ファイルを消さない。ファイルを移すときは`.meta`も一緒に移す。
- 画面に出すものはコードで作らず、シーンかプレハブに置く。数が変わる行や弾だけはプレハブから生成する。
- 色・文字の大きさ・角の丸みを直接書かない。`ThemedColor`・`ThemedTextSize`・`ThemedCorner`を付ける。
- ボタンや行を並べた親には`UiMenu`を付ける。項目を増減したら`UiMenu.Rebuild()`を呼ぶ。
- 入力は Input System で読む。古い`Input.GetKey`は動かない。
- キーボード・ゲームパッド・タッチのどれでも遊べるようにする。
- 指で押す所は縦横120以上にする（1920×1080のとき）。
- 自分で作るゆれと光には`GameSettings.ShakeStrength`と`GameSettings.FlashScale`を掛ける。
- 速さや待ち時間などの調整する値は、ScriptableObject か Inspector に出す。
- シーンを足したら Build Settings に入れ、`TemplateSceneConfigurationTests`の一覧にも足す。
- 素材を足したら、出どころと使用条件をクレジットに書く。使用条件が分からない素材は入れない。

## 作り終えたと言う前に

1. コンパイルエラーと Console のエラーが無い。
2. EditMode と PlayMode のテストが通る。通った数と失敗した数を報告する。
3. `Title`から Play して結果まで進み、タイトルへ戻れる。
4. 確かめていないことを、確かめたと書かない。
