using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>仮想のタッチ画面だけでポーズを操作できることと、押す所の大きさを確かめる。</summary>
    public sealed class TouchTests : ScreenTestBase
    {
        // 高さ1080の画面での長さ。横向きのスマホ（高さ360）では40になる。
        private const float FingerSize = 120f;

        [UnitySetUp]
        public IEnumerator Connect()
        {
            yield return ConnectTouchscreen();
        }

        [UnityTest]
        public IEnumerator PauseContinuesRetriesAndReturnsToTitle()
        {
            yield return OpenGame();
            yield return Tap("Open Button");
            yield return WaitForSettingsToOpen();
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Tap("Return To Title Button");
            yield return Tap("No Button");
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Tap("Close Button");
            yield return WaitForSettingsToClose();
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            var leftover = new GameObject("前の回の物");
            yield return Tap("Open Button");
            yield return WaitForSettingsToOpen();
            yield return Tap("Retry Button");
            yield return WaitUntil(() => leftover == null);
            yield return WaitForScene(GameScene);
            yield return WaitUntil(() => Settings.CanOpen, 10f);

            yield return Tap("Open Button");
            yield return WaitForSettingsToOpen();
            yield return Tap("Return To Title Button");
            yield return Tap("Yes Button");
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator EveryScreenButTitleHasAButtonThatOpensSettings()
        {
            Assert.That(GameObject.Find("Open Button"), Is.Null, "タイトルには「設定」が並びの中にある");

            foreach (string scene in SceneNames.Where(name => name != "Title").ToArray())
            {
                yield return Open(scene);
                if (Settings == null)
                {
                    continue;
                }

                yield return WaitUntil(() => Settings.CanOpen, 10f);
                yield return WaitForInput();
                string selected = SelectedName;
                yield return Tap("Open Button");
                yield return WaitForSettingsToOpen();
                yield return Tap("Close Button");
                yield return WaitForSettingsToClose();
                Assert.That(Time.timeScale, Is.EqualTo(1f), scene);
                Assert.That(SelectedName, Is.EqualTo(selected), $"{scene} の選んでいた項目に戻らない");
            }
        }

        [UnityTest]
        public IEnumerator TappingAnEmptyPlaceKeepsTheSelection()
        {
            string before = SelectedName;
            yield return Tap(EmptyPoint());
            Assert.That(SelectedName, Is.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator EachFingerIsToldApart()
        {
            yield return OpenGame();
            Vector2 button = ScreenPoint(GameObject.Find("Open Button"), 0.5f);
            Vector2 field = EmptyPoint();
            input.BeginTouch(1, button, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.IsPointerOverUi, Is.True);

            // ボタンを押さえた指がわずかに動いたのと同じフレームに、別の指で何も無い所を押す。
            input.BeginTouch(2, field, queueEventOnly: true, screen: touch);
            input.MoveTouch(1, button + Vector2.one, Vector2.one, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.IsPointerOverUi, Is.False, "今触れた指で決まる");
            Assert.That(UiInput.IsTouchOverUi(1), Is.True);
            Assert.That(UiInput.IsTouchOverUi(2), Is.False);
        }

        [UnityTest]
        public IEnumerator HeldPointFollowsTheLatestPressOutsideButtons()
        {
            yield return OpenGame();
            Vector2 button = ScreenPoint(GameObject.Find("Open Button"), 0.5f);
            Vector2 field = EmptyPoint();
            input.BeginTouch(1, button, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False);
            input.MoveTouch(1, field, field - button, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False, "ボタンから押し始めた指は、外へ動いても遊びに使わない");

            input.BeginTouch(2, field, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out Vector2 point), Is.True);
            Assert.That(point, Is.EqualTo(field));
            input.MoveTouch(2, field + Vector2.one, Vector2.one, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out point), Is.True);
            Assert.That(point, Is.EqualTo(field + Vector2.one));
            input.EndTouch(2, field, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False);

            yield return MoveMouse(field);
            input.Press(mouse.leftButton, queueEventOnly: true);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out point), Is.True, "マウスでも同じように使える");
            Assert.That(point, Is.EqualTo(field));
            input.Release(mouse.leftButton, queueEventOnly: true);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False);
        }

        [UnityTest]
        public IEnumerator OnScreenStickMovesThePlayerWithoutChangingTheDevice()
        {
            yield return OpenGame();
            var target = new GameObject("Stick", typeof(RectTransform), typeof(Image));
            target.transform.SetParent(GameObject.Find("UI Canvas").transform, false);
            var stick = target.AddComponent<OnScreenStick>();
            stick.controlPath = "<Gamepad>/leftStick";
            yield return null;

            Vector2 center = ScreenPoint(target, 0.5f);
            Vector2 pushed = center + new Vector2(Screen.width, 0f);
            InputAction move = InputSystem.actions.FindAction("Player/Move");
            input.BeginTouch(1, center, queueEventOnly: true, screen: touch);
            yield return null;
            input.MoveTouch(1, pushed, pushed - center, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => move.ReadValue<Vector2>().x > 0.9f);
            yield return null;
            Assert.That(UiInput.Device, Is.EqualTo(UiInputDevice.Touch), "ゲームパッドの案内に替わってしまう");
            input.EndTouch(1, pushed, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => move.ReadValue<Vector2>() == Vector2.zero);
        }

        [UnityTest]
        public IEnumerator EveryButtonIsLargeEnoughForAFinger()
        {
            foreach (string scene in SceneNames.ToArray())
            {
                yield return Open(scene);
                AssertFingerSized(scene, Object.FindObjectsByType<Selectable>());
                if (Settings == null)
                {
                    continue;
                }

                yield return OpenSettings();
                AssertFingerSized(scene + " の設定", SettingsPanel.GetComponentsInChildren<Selectable>());
                Settings.RequestReturnToTitle();
                yield return null;
                AssertFingerSized(scene + " の確認", GameObject.Find("Dialog Panel").GetComponentsInChildren<Selectable>());
            }
        }

        private static void AssertFingerSized(string place, Selectable[] targets)
        {
            var areas = new List<(string name, Rect area)>();
            foreach (Selectable target in targets.Where(target => target.IsInteractable() && !(target is Scrollbar)))
            {
                Rect area = TouchArea(place, target);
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
        private static Rect TouchArea(string place, Selectable target)
        {
            var graphic = target.GetComponent<Graphic>();
            Assert.That(graphic, Is.Not.Null,
                $"{place} の {target.name} に、指が反応する絵が付いていない。Prefabs/UI の SliderRow や ToggleRow を使う");
            Canvas canvas = graphic.canvas.rootCanvas;
            Rect rect = graphic.rectTransform.rect;
            Vector4 padding = graphic.raycastPadding;
            Matrix4x4 toCanvas = canvas.transform.worldToLocalMatrix * graphic.rectTransform.localToWorldMatrix;
            Vector2 a = toCanvas.MultiplyPoint3x4(new Vector3(rect.xMin + padding.x, rect.yMin + padding.y));
            Vector2 b = toCanvas.MultiplyPoint3x4(new Vector3(rect.xMax - padding.z, rect.yMax - padding.w));
            // 回したり裏返したりしたボタンでは、2つの角の順が入れ替わる。
            Vector2 min = Vector2.Min(a, b);
            Vector2 max = Vector2.Max(a, b);
            // 計算の端数で「重なっている」「足りない」とならないように丸める。
            return Rect.MinMaxRect(Mathf.Round(min.x), Mathf.Round(min.y), Mathf.Round(max.x), Mathf.Round(max.y));
        }
    }
}
