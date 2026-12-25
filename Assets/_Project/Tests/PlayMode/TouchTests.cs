using System.Collections;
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
            yield return WaitForPlay();

            yield return Tap("Open Button");
            yield return WaitForSettingsToOpen();
            yield return Tap("Return To Title Button");
            yield return Tap("Yes Button");
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator EveryScreenButTitleHasAButtonThatOpensSettings()
        {
            Assert.That(IsShown("Open Button"), Is.False, "タイトルには「設定」が並びの中にある");

            foreach (string scene in SceneNames.Where(name => name != "Title").ToArray())
            {
                yield return Open(scene);
                if (Settings == null)
                {
                    continue;
                }

                yield return WaitForPlay();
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

        // 左の親指を置いたまま、右の指が画面に触れることがある。右を離したら、また左の親指で動かせるようにする。
        [UnityTest]
        public IEnumerator HeldPointReturnsToTheFingerStillTouching()
        {
            yield return OpenGame();
            Vector2 field = EmptyPoint();
            Vector2 moved = field + new Vector2(0f, 20f);
            input.BeginTouch(1, field, queueEventOnly: true, screen: touch);
            yield return null;
            input.MoveTouch(1, moved, moved - field, queueEventOnly: true, screen: touch);
            yield return null;
            AssertHeld(moved, field);
            input.BeginTouch(2, field, queueEventOnly: true, screen: touch);
            yield return null;
            AssertHeld(field, field);
            input.EndTouch(2, field, queueEventOnly: true, screen: touch);
            yield return null;
            AssertHeld(moved, field);
            input.EndTouch(1, moved, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False);
        }

        // 1コマの長い端末では、触れた知らせと動いた知らせが同じフレームに届く。
        [UnityTest]
        public IEnumerator QuickSwipeKeepsThePlaceWhereItBegan()
        {
            yield return OpenGame();
            Vector2 field = EmptyPoint();
            Vector2 moved = field + new Vector2(0f, 20f);
            input.BeginTouch(1, field, queueEventOnly: true, screen: touch);
            input.MoveTouch(1, moved, moved - field, queueEventOnly: true, screen: touch);
            yield return null;
            AssertHeld(moved, field);
        }

        // 離した指の代わりにボタンを押した指を返すと、自機がボタンへ向かって動き続ける。
        [UnityTest]
        public IEnumerator FingerOnAButtonDoesNotReplaceTheOneJustLifted()
        {
            yield return OpenGame();
            Vector2 button = ScreenPoint(GameObject.Find("Open Button"), 0.5f);
            Vector2 field = EmptyPoint();
            input.BeginTouch(1, field, queueEventOnly: true, screen: touch);
            yield return null;
            AssertHeld(field, field);
            input.EndTouch(1, field, queueEventOnly: true, screen: touch);
            input.BeginTouch(2, button, queueEventOnly: true, screen: touch);
            yield return null;
            Assert.That(UiInput.IsTouchOverUi(2), Is.True);
            Assert.That(UiInput.TryGetHeldPoint(out _), Is.False);
        }

        // 「つづける」を押してから動き出すまでは、遊びのコードが押した所を読まない。その間に構えた指も使えるようにする。
        [UnityTest]
        public IEnumerator FingerPlacedJustBeforeResumingIsUsed()
        {
            yield return OpenGame();
            Vector2 field = EmptyPoint();
            yield return OpenSettings();
            Settings.Close();
            yield return null;
            input.BeginTouch(1, field, queueEventOnly: true, screen: touch);
            yield return WaitForSettingsToClose();
            Assert.That(UiInput.TryGetHeldPoint(out Vector2 point), Is.True);
            Assert.That(point, Is.EqualTo(field));
        }

        // FixedUpdate は、そのフレームの入力が届くより先に動く。そこで読む作品でも、触れた指を逃さない。
        [UnityTest]
        public IEnumerator FingerIsNotMissedWhenReadInFixedUpdate()
        {
            yield return OpenGame();
            Vector2 field = EmptyPoint();
            yield return new WaitForFixedUpdate();
            UiInput.TryGetHeldPoint(out _);
            input.BeginTouch(1, field, queueEventOnly: true, screen: touch);
            yield return null;
            yield return null;
            Assert.That(UiInput.TryGetHeldPoint(out Vector2 point), Is.True);
            Assert.That(point, Is.EqualTo(field));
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
            // 遊びの操作は作品ごとに消したり変えたりするので、スティックを直接読む。
            using var move = new InputAction(binding: "<Gamepad>/leftStick");
            move.Enable();
            input.BeginTouch(1, center, queueEventOnly: true, screen: touch);
            yield return null;
            input.MoveTouch(1, pushed, pushed - center, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => move.ReadValue<Vector2>().x > 0.9f);
            yield return null;
            Assert.That(UiInput.Device, Is.EqualTo(UiInputDevice.Touch), "ゲームパッドの案内に替わってしまう");
            input.EndTouch(1, pushed, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => move.ReadValue<Vector2>() == Vector2.zero);
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator TouchPadAppearsForFingersAndHidesBehindMenus()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<TouchPad>("Assets/_Project/Prefabs/UI/TouchPad.prefab");
            if (prefab == null)
            {
                Assert.Ignore("画面のスティックとボタンを使っていない");
            }

            TouchPad pad = Object.Instantiate(prefab, GameObject.Find("UI Canvas").transform);
            GameObject controls = pad.transform.Find("Controls").gameObject;
            yield return Tap(EmptyPoint());
            Assert.That(controls.activeSelf, Is.False, "ボタンの並びが開いている間は隠れている");
            GameObject.Find("UI Canvas/Menu").SetActive(false);
            yield return WaitUntil(() => controls.activeSelf);
            AssertFingerSized("TouchPad", controls.GetComponentsInChildren<OnScreenControl>());

            // 作品に合わせて、片方を消したりほかのボタンに変えたりしても通るようにする。
            var button = controls.GetComponentInChildren<OnScreenButton>();
            if (button != null)
            {
                yield return PressAndRelease(button);
            }

            var stick = controls.GetComponentInChildren<OnScreenStick>();
            if (stick != null)
            {
                yield return PauseWhileTilted(stick, controls);
            }

            yield return Press(keyboard.spaceKey);
            yield return null;
            Assert.That(controls.activeSelf, Is.False, "キーボードで遊び始めたら消える");

            // 出したままシーンが替わっても、エラーを出さない。
            yield return Tap(EmptyPoint());
            yield return WaitUntil(() => controls.activeSelf);
            yield return Open("Title");
        }

        private IEnumerator PressAndRelease(OnScreenButton button)
        {
            using var action = new InputAction(binding: button.controlPath);
            action.Enable();
            Vector2 point = ScreenPoint(button.gameObject, 0.5f);
            input.BeginTouch(1, point, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => action.IsPressed());
            input.EndTouch(1, point, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => !action.IsPressed());
        }

        // スティックを倒したままポーズしても、戻ったときは真ん中にある。
        private IEnumerator PauseWhileTilted(OnScreenStick stick, GameObject controls)
        {
            var knob = (RectTransform)stick.transform;
            Vector2 home = knob.anchoredPosition;
            Vector2 point = ScreenPoint(knob.gameObject, 0.5f);
            var aside = new Vector2(Screen.width * 0.05f, 0f);
            input.BeginTouch(1, point, queueEventOnly: true, screen: touch);
            yield return null;
            input.MoveTouch(1, point + aside, aside, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => knob.anchoredPosition != home);
            yield return OpenSettings();
            Assert.That(controls.activeSelf, Is.False);
            input.EndTouch(1, point + aside, queueEventOnly: true, screen: touch);
            yield return WaitForSettingsToOpen();
            yield return Tap("Close Button");
            yield return WaitUntil(() => controls.activeSelf);
            Assert.That(knob.anchoredPosition, Is.EqualTo(home));
        }
#endif

        [UnityTest]
        public IEnumerator EveryButtonIsLargeEnoughForAFinger()
        {
            foreach (string scene in SceneNames.ToArray())
            {
                yield return Open(scene);
                // 画面に出すスティックとボタンは、指で遊ぶときだけ現れるので、隠れている物も調べる。
                AssertFingerSized(scene, Object.FindObjectsByType<Selectable>()
                    .Concat<Component>(Object.FindObjectsByType<OnScreenControl>(FindObjectsInactive.Include)));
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

        private static void AssertHeld(Vector2 point, Vector2 start)
        {
            Assert.That(UiInput.TryGetHeldPoint(out Vector2 heldPoint, out Vector2 heldStart), Is.True);
            Assert.That((heldPoint, heldStart), Is.EqualTo((point, start)));
        }
    }
}
