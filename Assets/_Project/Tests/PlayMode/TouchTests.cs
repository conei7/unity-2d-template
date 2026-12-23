using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>仮想のタッチ画面だけで全画面を行き来できることと、押す所の大きさを確かめる。</summary>
    public sealed class TouchTests : ScreenTestBase
    {
        // 高さ1080の画面での長さ。横向きのスマホ（高さ360）では40になる。
        private const float FingerSize = 120f;

        private Touchscreen touch;

        [UnitySetUp]
        public IEnumerator ConnectTouchscreen()
        {
            touch = InputSystem.AddDevice<Touchscreen>();
            yield return null;
        }

        [UnityTest]
        public IEnumerator TouchGoesAroundEveryScreen()
        {
            yield return Tap("Records Button");
            yield return WaitForScene("Extras");
            foreach (string screen in new[] { "Statistics", "Achievements", "Gallery", "Credits" })
            {
                yield return Tap(screen + " Button");
                yield return WaitForScene(screen);
                if (screen == "Gallery")
                {
                    yield return Tap("Slot 1");
                    yield return Tap("Detail/Info/Menu/Close Button");
                    Assert.That(GameObject.Find("Detail"), Is.Null);
                }

                yield return Tap("Back Button");
                yield return WaitForScene("Extras");
            }

            yield return Tap("Back Button");
            yield return WaitForScene("Title");

            yield return Tap("Settings Button");
            yield return WaitForPanel();
            GameObject slider = GameObject.Find("SE Row/Slider");
            yield return Swipe(ScreenPoint(slider, 0.6f), ScreenPoint(slider, 0.25f));
            Assert.That(AudioManager.Instance.SeVolume, Is.EqualTo(0.25f).Within(0.03f));

            GameSettings.ReduceFlash = false;
            slider = GameObject.Find("Shake Row/Slider");
            yield return Swipe(ScreenPoint(slider, 0.9f), ScreenPoint(slider, 0.5f));
            Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.5f).Within(0.03f));
            yield return Tap("Reduce Flash Row");
            Assert.That(GameSettings.ReduceFlash, Is.True);
            yield return Tap("Full Screen Row");
            Assert.That(GameSettings.FullScreen, Is.True);
            yield return Tap("Full Screen Row");
            Assert.That(GameSettings.FullScreen, Is.False);
            yield return Tap("Close Button");
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);

            yield return Tap("Quit Button");
            yield return Tap("No Button");
            Assert.That(GameObject.Find("Dialog Panel"), Is.Null);

            yield return Tap("Start Button");
            yield return WaitForScene("Game");
            yield return Tap("Open Button");
            yield return WaitForPanel();
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Tap("Return To Title Button");
            yield return Tap("No Button");
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Tap("Close Button");
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            yield return Tap("Finish Button");
            yield return WaitForScene("Result");
            yield return Tap("Retry Button");
            yield return WaitForScene("Game");
            yield return Tap("Open Button");
            yield return WaitForPanel();
            yield return Tap("Return To Title Button");
            yield return Tap("Yes Button");
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator EveryScreenButTitleHasAButtonThatOpensSettings()
        {
            Assert.That(GameObject.Find("Open Button"), Is.Null, "タイトルには「設定」が並びの中にある");

            foreach (string scene in new[] { "Game", "Result", "Extras", "Statistics", "Achievements", "Gallery", "Credits" })
            {
                yield return SceneManager.LoadSceneAsync(scene);
                yield return null;
                yield return null;
                string selected = SelectedLabel;
                string label = GameObject.Find("Open Button").GetComponentInChildren<TMP_Text>().text;
                Assert.That(label, Is.EqualTo(scene == "Game" ? "ポーズ" : "設定"), scene);

                yield return Tap("Open Button");
                yield return WaitForPanel();
                yield return Tap("Close Button");
                yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
                Assert.That(Time.timeScale, Is.EqualTo(1f), scene);
                Assert.That(SelectedLabel, Is.EqualTo(selected), $"{scene} の選んでいた項目に戻らない");
            }
        }

        [UnityTest]
        public IEnumerator LongCreditsScrollByFinger()
        {
            yield return SceneManager.LoadSceneAsync("Credits");
            yield return null;
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            yield return MakeCreditsLong(scroll);

            Vector2 middle = ScreenPoint(scroll.viewport.gameObject, 0.5f);
            var stroke = new Vector2(0f, Screen.height * 0.2f);
            yield return Swipe(middle - stroke, middle + stroke);
            Assert.That(scroll.verticalNormalizedPosition, Is.LessThan(0.95f), "指の動きについてこない");
            for (int i = 0; i < 20 && scroll.verticalNormalizedPosition > 0.01f; i++)
            {
                yield return Swipe(middle - stroke, middle + stroke);
            }

            Assert.That(scroll.verticalNormalizedPosition, Is.LessThanOrEqualTo(0.01f));
            yield return Tap("Back Button");
            yield return WaitForScene("Extras");
        }

        [UnityTest]
        public IEnumerator LongRecordsScrollByFinger()
        {
            yield return OpenAchievementsWithManyItems(12);
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            Vector2 middle = ScreenPoint(scroll.viewport.gameObject, 0.5f);
            var stroke = new Vector2(0f, Screen.height * 0.2f);
            for (int i = 0; i < 20 && scroll.verticalNormalizedPosition > 0.01f; i++)
            {
                yield return Swipe(middle - stroke, middle + stroke);
            }

            Assert.That(scroll.verticalNormalizedPosition, Is.LessThanOrEqualTo(0.01f));
            yield return Tap("Back Button");
            yield return WaitForScene("Extras");
        }

        [UnityTest]
        public IEnumerator KeyHintIsHiddenWhileTouching()
        {
            var hint = GameObject.Find("UI Canvas/Help Footer/Key Hint").GetComponent<TMP_Text>();
            yield return Press(keyboard.downArrowKey);
            Assert.That(hint.text, Is.Not.Empty);
            yield return Tap("UI Canvas/Scene Title");
            Assert.That(hint.text, Is.Empty);
            Assert.That(SelectedLabel, Is.Not.EqualTo("(なし)"), "何もない所に触っても選択は残る");
        }

        [UnityTest]
        public IEnumerator EveryButtonIsLargeEnoughForAFinger()
        {
            string[] scenes =
            {
                "Title", "Game", "Result", "Extras", "Statistics", "Achievements", "Gallery", "Credits"
            };
            foreach (string scene in scenes)
            {
                yield return SceneManager.LoadSceneAsync(scene);
                yield return null;
                yield return null;
                AssertFingerSized(scene);

                var settings = Object.FindAnyObjectByType<SettingsMenuController>();
                settings.Open();
                yield return null;
                AssertFingerSized(scene + " の設定", "Settings Panel");
                settings.RequestReturnToTitle();
                yield return null;
                AssertFingerSized(scene + " の確認", "Dialog Panel");
                settings.GetComponentInChildren<ConfirmationDialog>(true).Cancel();
                settings.Close();
                yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            }

            yield return SceneManager.LoadSceneAsync("Gallery");
            yield return null;
            yield return null;
            yield return Tap("Slot 1");
            AssertFingerSized("ギャラリーの中身", "Detail");
        }

        private static void AssertFingerSized(string place, string rootName = null)
        {
            Selectable[] targets = rootName != null
                ? GameObject.Find(rootName).GetComponentsInChildren<Selectable>()
                : Object.FindObjectsByType<Selectable>();
            targets = targets.Where(target => target.IsInteractable() && !(target is Scrollbar)).ToArray();
            Assert.That(targets, Is.Not.Empty, place);

            var areas = new List<(string name, Rect area)>();
            foreach (Selectable target in targets)
            {
                Rect area = TouchArea(target);
                Assert.That(area.width, Is.GreaterThanOrEqualTo(FingerSize), $"{place} の {target.name} の幅");
                Assert.That(area.height, Is.GreaterThanOrEqualTo(FingerSize), $"{place} の {target.name} の高さ");
                foreach ((string name, Rect other) in areas)
                {
                    Assert.That(area.Overlaps(other), Is.False, $"{place} の {target.name} と {name} の押す所が重なっている");
                }

                areas.Add((target.name, area));
            }
        }

        // 見た目より広げた分も含めた、指が反応する範囲。画面の大きさによらず高さ1080の長さで返す。
        private static Rect TouchArea(Selectable target)
        {
            var graphic = target.GetComponent<Graphic>();
            Canvas canvas = graphic.canvas.rootCanvas;
            Rect rect = graphic.rectTransform.rect;
            Vector4 padding = graphic.raycastPadding;
            Matrix4x4 toCanvas = canvas.transform.worldToLocalMatrix * graphic.rectTransform.localToWorldMatrix;
            Vector2 min = toCanvas.MultiplyPoint3x4(new Vector3(rect.xMin + padding.x, rect.yMin + padding.y));
            Vector2 max = toCanvas.MultiplyPoint3x4(new Vector3(rect.xMax - padding.z, rect.yMax - padding.w));
            // 計算の端数で「重なっている」「足りない」とならないように丸める。
            return Rect.MinMaxRect(Mathf.Round(min.x), Mathf.Round(min.y), Mathf.Round(max.x), Mathf.Round(max.y));
        }

        private static IEnumerator WaitForPanel()
        {
            yield return WaitUntil(() =>
            {
                GameObject panel = GameObject.Find("Settings Panel");
                return panel != null && panel.GetComponent<CanvasGroup>().alpha >= 1f;
            });
        }

        private IEnumerator Tap(string objectName)
        {
            GameObject target = GameObject.Find(objectName);
            Assert.That(target, Is.Not.Null, $"{objectName} が画面にない");
            Vector2 point = ScreenPoint(target, 0.5f);
            input.BeginTouch(1, point, queueEventOnly: true, screen: touch);
            yield return null;
            input.EndTouch(1, point, queueEventOnly: true, screen: touch);
            yield return null;
            yield return null;
        }

        private IEnumerator Swipe(Vector2 from, Vector2 to)
        {
            const int Steps = 8;
            input.BeginTouch(1, from, queueEventOnly: true, screen: touch);
            yield return null;
            for (int i = 1; i <= Steps; i++)
            {
                input.MoveTouch(1, Vector2.Lerp(from, to, i / (float)Steps), (to - from) / Steps, queueEventOnly: true, screen: touch);
                yield return null;
            }

            input.EndTouch(1, to, queueEventOnly: true, screen: touch);
            yield return null;
        }
    }
}
