using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>
    /// 設定の項目が効くこと、残ること、前の版の記録を読めることを確かめる。
    /// 使わない行を消しただけなら、直さなくてよい。行を足したら Rows に入れて、値が変わるテストも書く。
    /// </summary>
    public sealed class SettingsItemsTests : ScreenTestBase
    {
        // 上から並んでいる順。
        private static readonly string[] Rows =
        {
            "BGM Row", "SE Row", "Shake Row", "Reduce Flash Row", "Full Screen Row"
        };

        [UnityTest]
        public IEnumerator RowsAreInOrder()
        {
            yield return OpenSettings();
            string[] items = Rows.Where(HasSettingsRow).Append("Close Button").ToArray();
            Assert.That(SelectedName, Is.EqualTo(items[0]));
            foreach (string expected in items.Skip(1))
            {
                yield return Press(keyboard.downArrowKey);
                Assert.That(SelectedName, Is.EqualTo(expected));
            }
        }

        [UnityTest]
        public IEnumerator EverySettingChangesByKeyboard()
        {
            yield return OpenSettings();
            if (HasSettingsRow("BGM Row"))
            {
                yield return Select("BGM Row");
                yield return Press(keyboard.rightArrowKey);
                Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.6f).Within(0.001f));
                Assert.That(ValueOf("BGM Row"), Is.EqualTo("60"));
                Assert.That(MixerVolume("BGMVolume"), Is.EqualTo(0.6f).Within(0.01f), "鳴る音の大きさも変わる");
            }

            if (HasSettingsRow("SE Row"))
            {
                yield return Select("SE Row");
                yield return Press(keyboard.leftArrowKey);
                Assert.That(AudioManager.Instance.SeVolume, Is.EqualTo(0.4f).Within(0.001f));
                Assert.That(MixerVolume("SEVolume"), Is.EqualTo(0.4f).Within(0.01f), "鳴る音の大きさも変わる");
            }

            if (HasSettingsRow("Shake Row"))
            {
                yield return Select("Shake Row");
                yield return Press(keyboard.leftArrowKey);
                Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.9f).Within(0.001f));
                Assert.That(ValueOf("Shake Row"), Is.EqualTo("90"));
            }

            if (HasSettingsRow("Reduce Flash Row"))
            {
                yield return Select("Reduce Flash Row");
                yield return Press(keyboard.enterKey);
                Assert.That(GameSettings.ReduceFlash, Is.True);
                Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オン"));
                yield return Press(keyboard.rightArrowKey);
                Assert.That(GameSettings.ReduceFlash, Is.True, "オンのときに右を押しても変わらない");
                yield return Press(keyboard.leftArrowKey);
                Assert.That(GameSettings.ReduceFlash, Is.False);
                Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オフ"));
            }

            if (HasSettingsRow("Full Screen Row"))
            {
                yield return Select("Full Screen Row");
                yield return Press(keyboard.enterKey);
                Assert.That(GameSettings.FullScreen, Is.True);
                Assert.That(ValueOf("Full Screen Row"), Is.EqualTo("オン"));
            }
        }

        [UnityTest]
        public IEnumerator EverySettingChangesByGamepad()
        {
            yield return ConnectGamepad();
            yield return OpenSettings();
            if (HasSettingsRow("BGM Row"))
            {
                yield return Select("BGM Row");
                yield return PushStick(Vector2.right);
                Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.6f).Within(0.001f));
            }

            if (HasSettingsRow("Shake Row"))
            {
                yield return Select("Shake Row");
                yield return PushStick(Vector2.left);
                Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.9f).Within(0.001f));
            }

            if (HasSettingsRow("Reduce Flash Row"))
            {
                yield return Select("Reduce Flash Row");
                yield return Press(pad.buttonSouth);
                Assert.That(GameSettings.ReduceFlash, Is.True);
                yield return PushStick(Vector2.left);
                Assert.That(GameSettings.ReduceFlash, Is.False);
            }

            if (HasSettingsRow("Full Screen Row"))
            {
                yield return Select("Full Screen Row");
                yield return Press(pad.dpad.right);
                Assert.That(GameSettings.FullScreen, Is.True);
                yield return Press(pad.buttonSouth);
                Assert.That(GameSettings.FullScreen, Is.False);
            }
        }

        [UnityTest]
        public IEnumerator EverySettingChangesByTouch()
        {
            yield return ConnectTouchscreen();
            yield return OpenSettings();
            yield return WaitForSettingsToOpen();
            if (HasSettingsRow("SE Row"))
            {
                GameObject slider = GameObject.Find("SE Row/Slider");
                yield return Swipe(ScreenPoint(slider, 0.6f), ScreenPoint(slider, 0.25f));
                Assert.That(AudioManager.Instance.SeVolume, Is.EqualTo(0.25f).Within(0.03f));
            }

            if (HasSettingsRow("Shake Row"))
            {
                GameObject slider = GameObject.Find("Shake Row/Slider");
                yield return Swipe(ScreenPoint(slider, 0.9f), ScreenPoint(slider, 0.5f));
                Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.5f).Within(0.03f));
            }

            if (HasSettingsRow("Reduce Flash Row"))
            {
                yield return Tap("Reduce Flash Row");
                Assert.That(GameSettings.ReduceFlash, Is.True);
            }

            if (HasSettingsRow("Full Screen Row"))
            {
                yield return Tap("Full Screen Row");
                Assert.That(GameSettings.FullScreen, Is.True);
            }
        }

        [UnityTest]
        public IEnumerator SettingsAreShownAgainAfterReopening()
        {
            GameSettings.ShakeStrength = 0.4f;
            GameSettings.ReduceFlash = true;
            PlayerPrefs.Save();
            yield return ReopenWithSavedValues();
            AssertValue("Shake Row", "40");
            AssertValue("Reduce Flash Row", "オン");
        }

        [UnityTest]
        public IEnumerator SaveFromThePreviousVersionIsRead()
        {
            // 前の版が残したのは音量の2つだけ。
            PlayerPrefs.DeleteKey(GameSettings.ShakeKey);
            PlayerPrefs.DeleteKey(GameSettings.ReduceFlashKey);
            PlayerPrefs.SetFloat(AudioManager.BgmVolumeKey, 0.3f);
            PlayerPrefs.SetFloat(AudioManager.SeVolumeKey, 0.6f);
            yield return ReopenWithSavedValues();
            Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.3f).Within(0.001f));
            Assert.That(AudioManager.Instance.SeVolume, Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(GameSettings.ShakeStrength, Is.EqualTo(1f), "記録が無ければ作ったとおりにゆれる");
            Assert.That(GameSettings.ReduceFlash, Is.False);
            AssertValue("BGM Row", "30");
            AssertValue("SE Row", "60");
            AssertValue("Shake Row", "100");
            AssertValue("Reduce Flash Row", "オフ");
        }

        [UnityTest]
        public IEnumerator ShakeFollowsTheSettingAndReturnsToTheSamePlace()
        {
            var target = new GameObject("Shake Target");
            target.transform.position = new Vector3(3f, 2f, -10f);
            Vector3 home = target.transform.position;
            var shake = target.AddComponent<ScreenShake>();

            GameSettings.ShakeStrength = 0f;
            float none = 0f;
            yield return MeasureShake(shake, home, value => none = value);
            GameSettings.ShakeStrength = 0.3f;
            float weak = 0f;
            yield return MeasureShake(shake, home, value => weak = value);
            GameSettings.ShakeStrength = 1f;
            float strong = 0f;
            yield return MeasureShake(shake, home, value => strong = value);

            Assert.That(none, Is.EqualTo(0f));
            Assert.That(weak, Is.GreaterThan(0f));
            Assert.That(strong, Is.GreaterThan(weak));
            Assert.That(Vector3.Distance(target.transform.position, home), Is.LessThan(0.0001f));
            Object.Destroy(target);
        }

        [UnityTest]
        public IEnumerator FlashFollowsTheSettingAndNeverBlinksFast()
        {
            var target = new GameObject("Flash Target", typeof(RectTransform), typeof(Image));
            target.transform.SetParent(Object.FindAnyObjectByType<Canvas>().transform, false);
            var image = target.GetComponent<Image>();
            var flash = target.AddComponent<ScreenFlash>();
            Assert.That(image.enabled, Is.False);

            flash.Flash(new Color(1f, 1f, 1f, 0.5f));
            float normal = image.color.a;
            GameSettings.ReduceFlash = true;
            flash.Flash(new Color(1f, 1f, 1f, 0.5f));
            float reduced = image.color.a;
            Assert.That(normal, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(reduced, Is.EqualTo(0.2f).Within(0.01f));

            flash.Flash(Color.white);
            flash.Flash(Color.red);
            Assert.That(image.color.g, Is.EqualTo(1f), "1秒に4回目は光らない");
            yield return WaitUntil(() => !image.enabled);
            Object.Destroy(target);
        }

        [UnityTest]
        public IEnumerator SettingsScreenShowsASampleOfShakeAndFlash()
        {
            GameSettings.ShakeStrength = 0.9f;
            yield return OpenSettings();
            Transform menu = GameObject.Find("Settings Panel/Menu").transform;
            Vector3 home = menu.localPosition;
            if (HasSettingsRow("Shake Row"))
            {
                yield return Select("Shake Row");
                input.Press(keyboard.rightArrowKey);
                float farthest = 0f;
                for (int i = 0; i < 30; i++)
                {
                    yield return null;
                    farthest = Mathf.Max(farthest, Vector3.Distance(menu.localPosition, home));
                }

                input.Release(keyboard.rightArrowKey);
                Assert.That(farthest, Is.GreaterThan(0.5f), "ポーズ中でも見本がゆれる");
                Assert.That(menu.localPosition.x, Is.EqualTo(home.x).Within(0.01f), "横にゆらすとスライダーの値がぶれる");
            }

            if (HasSettingsRow("Reduce Flash Row"))
            {
                yield return Select("Reduce Flash Row");
                yield return Press(keyboard.enterKey);
                var image = Object.FindAnyObjectByType<ScreenFlash>().GetComponent<Image>();
                Assert.That(image.enabled, Is.True);
                yield return WaitUntil(() => !image.enabled);
            }

            Settings.Close();
            yield return WaitForSettingsToClose();
            Assert.That(Vector3.Distance(menu.localPosition, home), Is.LessThan(0.01f));
        }

        // Audio Mixer に届いた大きさ。デシベルを 0〜1 に直す。
        private static float MixerVolume(string parameter)
        {
            AudioMixer mixer = Resources.FindObjectsOfTypeAll<AudioMixer>().First();
            Assert.That(mixer.GetFloat(parameter, out float decibels), Is.True, parameter);
            return Mathf.Pow(10f, decibels / 20f);
        }

        private static void AssertValue(string row, string expected)
        {
            if (HasSettingsRow(row))
            {
                Assert.That(ValueOf(row), Is.EqualTo(expected), row);
            }
        }

        private static string ValueOf(string row)
        {
            return GameObject.Find(row + "/Value").GetComponent<TMP_Text>().text;
        }

        // 起動し直したときと同じように、残っている記録から読み直して設定を開く。
        private static IEnumerator ReopenWithSavedValues()
        {
            Object.Destroy(AudioManager.Instance.gameObject);
            yield return null;
            yield return Open("Title");
            yield return OpenSettings();
        }

        private static IEnumerator MeasureShake(ScreenShake shake, Vector3 home, System.Action<float> result)
        {
            float farthest = 0f;
            float end = Time.realtimeSinceStartup + 0.8f;
            shake.Shake();
            while (Time.realtimeSinceStartup < end)
            {
                yield return null;
                farthest = Mathf.Max(farthest, Vector3.Distance(shake.transform.position, home));
            }

            result(farthest);
        }
    }
}
