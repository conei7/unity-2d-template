using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    // Game のシーンに初めから置いてある「クリアする」ボタンのテスト。
    // 自分のゲームを作ったらボタンと一緒にこのファイルを消し、自分のゲームのテストを書く。
    public sealed class GamePlaceholderTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator FinishButtonOpensTheResult()
        {
            yield return Open("Game");
            Assert.That(SelectedName, Is.EqualTo("Finish Button"));
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Result");
        }
    }
}
