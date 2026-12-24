// プレハブを直接読むので、Editor でだけ動かす。
#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TMPro;
using Unity2DTemplate.Features;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>操作のヒントが、覚えるまで出て、覚えたら出なくなることを確かめる。</summary>
    public sealed class OneTimeHintTests : ScreenTestBase
    {
        private OneTimeHint hint;

        private bool HintIsShown => hint.GetComponentInChildren<UiPanelFade>() != null;

        [UnityTest]
        public IEnumerator HintStaysUntilTheActionIsDoneAndNeverComesBack()
        {
            yield return MakeHint("test_a");
            Assert.That(HintIsShown, Is.True);
            hint.Done();
            yield return WaitUntil(() => !HintIsShown);

            yield return MakeHint("test_a");
            Assert.That(HintIsShown, Is.False);
            hint.Show();
            yield return null;
            Assert.That(HintIsShown, Is.False, "覚えた操作は、頼まれても出さない");

            yield return MakeHint("test_b");
            Assert.That(HintIsShown, Is.True, "ほかの操作のヒントは出る");
        }

        [UnityTest]
        public IEnumerator TextFollowsTheDevice()
        {
            yield return ConnectGamepad();
            yield return ConnectTouchscreen();
            yield return MakeHint("test_c");
            var label = hint.GetComponentInChildren<TMP_Text>();
            yield return Press(pad.dpad.down);
            yield return null;
            Assert.That(label.text, Is.EqualTo("スティックで動く"));
            yield return Press(keyboard.downArrowKey);
            yield return null;
            Assert.That(label.text, Is.EqualTo("矢印キーで動く"));
            yield return Tap(EmptyPoint());
            Assert.That(label.text, Is.EqualTo("矢印キーで動く"), "指の文が空なら、キーボードの文を出す");
        }

        private IEnumerator MakeHint(string id)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<OneTimeHint>("Assets/_Project/Prefabs/UI/OneTimeHint.prefab");
            if (prefab == null)
            {
                Assert.Ignore("操作のヒントを使っていない");
            }

            Canvas canvas = new GameObject("Test Canvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.gameObject.SetActive(false);
            hint = Object.Instantiate(prefab, canvas.transform);
            JsonUtility.FromJsonOverwrite(
                $"{{\"id\":\"{id}\",\"keyboardText\":\"矢印キーで動く\",\"gamepadText\":\"スティックで動く\",\"touchText\":\"\"}}",
                hint);
            canvas.gameObject.SetActive(true);
            yield return null;
        }
    }
}
#endif
