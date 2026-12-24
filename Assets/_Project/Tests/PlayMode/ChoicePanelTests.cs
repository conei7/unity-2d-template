// プレハブを直接読むので、Editor でだけ動かす。
#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>ボタンで選ぶ窓を、説明書の「負けたとき」のとおりに使って確かめる。</summary>
    public sealed class ChoicePanelTests : ScreenTestBase
    {
        private UiPanelFade panel;
        private Button[] buttons;

        [UnityTest]
        public IEnumerator MashingIsIgnoredAndTheGameCanBeRetried()
        {
            yield return OpenPanel();
            yield return Press(keyboard.enterKey);
            input.Set(mouse.position, ScreenPoint(buttons[0].gameObject, 0.5f));
            yield return Click();
            Assert.That(ScreenFader.IsLeaving, Is.False, "遊んでいたときの連打で、ボタンが押された");

            yield return WaitUntil(() => SelectedName == buttons[0].name);
            AssertFingerSized("ボタンで選ぶ窓", buttons);
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => panel == null && !ScreenFader.IsLeaving);
            yield return WaitForPlay();
            Assert.That(GameTime.IsPaused, Is.False, "やり直したら動き出す");
        }

        [UnityTest]
        public IEnumerator GamepadChoosesTheOtherButton()
        {
            yield return ConnectGamepad();
            yield return OpenPanel();
            yield return WaitUntil(() => SelectedName == buttons[0].name);
            yield return Press(pad.dpad.right);
            Assert.That(SelectedName, Is.EqualTo(buttons[1].name));
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Title");
        }

        private IEnumerator OpenPanel()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<UiPanelFade>("Assets/_Project/Prefabs/UI/ChoicePanel.prefab");
            if (prefab == null)
            {
                Assert.Ignore("ボタンで選ぶ窓を使っていない");
            }

            yield return OpenGame();
            panel = Object.Instantiate(prefab, GameObject.Find("UI Canvas").transform);
            buttons = panel.GetComponentsInChildren<Button>(true);
            buttons[0].onClick.AddListener(Settings.Retry);
            buttons[1].onClick.AddListener(() => Settings.LeaveTo("Title"));
            Settings.CanOpen = false;
            GameTime.SetPaused(true);
            panel.Open();
            yield return null;
        }
    }
}
#endif
