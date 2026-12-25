using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>
    /// 全部の画面の写真を Logs/Screens に入れ、ボタンが画面からはみ出していないことも確かめる。
    /// 文字の重なりや、合わない色はテストでは分からないので、写真を見て確かめる。
    /// </summary>
    public sealed class ScreenPicturesTests : ScreenTestBase
    {
        // 現れる動きと、点数の数え上げが終わるまで待つ。
        private const float SettleSeconds = 1f;

        [UnityTest, Timeout(600000)]
        public IEnumerator EveryScreenCanBeDrawnInThreeShapes()
        {
            foreach (string scene in SceneNames.ToArray())
            {
                yield return Open(scene);
                yield return TakePictures(scene, AssertOnScreen, SettleSeconds);
            }

            yield return Open(SceneNames.First());
            if (Object.FindAnyObjectByType<SettingsMenuController>() != null)
            {
                yield return OpenSettings();
                yield return WaitForSettingsToOpen();
                yield return TakePictures(SceneNames.First() + " Settings", AssertOnScreen);
            }

            yield return OpenGame();
            if (Object.FindAnyObjectByType<TouchPad>() != null)
            {
                yield return ConnectTouchscreen();
                yield return Tap(EmptyPoint());
                yield return TakePictures(GameScene + " Touch");
            }

            yield return OpenSettings();
            yield return WaitForSettingsToOpen();
            yield return TakePictures(GameScene + " Pause", AssertOnScreen);
        }
    }
}
