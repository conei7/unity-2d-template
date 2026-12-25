using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>ボタンの並びをキーで移る決まりと、項目が増減したときの動きを確かめる。</summary>
    public sealed class UiMenuTests : ScreenTestBase
    {
        private UiMenu menu;

        [UnityTest]
        public IEnumerator GridMovesInTwoDirectionsAndSkipsLockedItems()
        {
            // 1 2 3
            // 4 5 6   6 は押せない
            // もどる
            yield return MakeGrid(3, "1", "2", "3", "4", "5", "6");
            AddButton("もどる", menu.transform);
            Lock("6");
            yield return null;

            Assert.That(SelectedName, Is.EqualTo("1"));
            yield return Press(keyboard.rightArrowKey);
            Assert.That(SelectedName, Is.EqualTo("2"));
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("5"), "上下では同じ列へ移る");
            yield return Press(keyboard.rightArrowKey);
            Assert.That(SelectedName, Is.EqualTo("4"), "押せない項目は飛ばして、段の反対の端へ回る");
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("もどる"));
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("1"), "1つだけの段から格子へは、左端から入る");
            yield return Select("もどる");
            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedName, Is.EqualTo("4"));
        }

        // ステージが1つずつ開いていくと、途中でこの形になる。
        [UnityTest]
        public IEnumerator GridWithGapsMovesToTheNearestColumn()
        {
            // 1 2 3
            // 4 5 6   4 は押せない
            // 7
            yield return MakeGrid(3, "1", "2", "3", "4", "5", "6", "7");
            Lock("4");
            yield return null;

            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("5"), "同じ列に無ければ、一番近い列へ移る");
            yield return Select("7");
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("1"), "1つしか無い段でも、列は左端のまま");
        }

        [UnityTest]
        public IEnumerator RemovedItemHandsTheSelectionToItsPlace()
        {
            yield return MakeGrid(4, "1", "2", "3", "4");
            yield return Select("2");
            Object.Destroy(Item("2"));
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("3"), "消えた項目の場所に来た項目を選ぶ");
            yield return Press(keyboard.leftArrowKey);
            Assert.That(SelectedName, Is.EqualTo("1"), "消えた項目は通らない");
        }

        // 品物を買ってお金が足りなくなると、押した項目がそのまま押せなくなる。
        // そこで選択が隣へ移ると、続けて押したときに違う物を買ってしまう。
        [UnityTest]
        public IEnumerator LockedItemStaysSelectedUntilThePlayerMoves()
        {
            yield return MakeGrid(1, "1", "2", "3");
            var pressed = new List<string>();
            foreach (string name in new[] { "1", "2", "3" })
            {
                Item(name).GetComponent<Button>().onClick.AddListener(() =>
                {
                    pressed.Add(name);
                    Lock("2");
                });
            }

            yield return Select("2");
            for (int i = 0; i < 3; i++)
            {
                yield return Press(keyboard.enterKey);
            }

            Assert.That(SelectedName, Is.EqualTo("2"));
            Assert.That(pressed, Is.EqualTo(new[] { "2" }));
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("3"));
            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedName, Is.EqualTo("1"), "離れたあとは、押せない項目を通らない");
        }

        [UnityTest]
        public IEnumerator ListCanBeClearedAndFilledAgain()
        {
            yield return MakeGrid(1, "1", "2");
            foreach (string name in new[] { "1", "2" })
            {
                Object.Destroy(Item(name));
            }

            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("(なし)"));
            AddButton("3", menu.transform.Find("Items"));
            AddButton("4", menu.transform.Find("Items"));
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("3"));
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("4"));
        }

        [UnityTest]
        public IEnumerator ReopenedMenuStartsFromTheFirstItem()
        {
            yield return MakeGrid(2, "1", "2");
            yield return Press(keyboard.rightArrowKey);
            menu.enabled = false;
            yield return null;
            menu.enabled = true;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("1"));

            menu.enabled = false;
            menu.First = Item("2").GetComponent<Selectable>();
            menu.enabled = true;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("2"), "コードで決めた項目から始まる");
        }

        // ステージの札のように、同じプレハブから並べた項目でも、前に選んでいた物へ戻る。
        [UnityTest]
        public IEnumerator CardsMadeFromDataReopenAtTheLastOne()
        {
            yield return MakeGrid(1, "Card");
            JsonUtility.FromJsonOverwrite("{\"returnsToLastItem\":true}", menu);
            GameObject sample = Item("Card");
            var cards = new List<Button>();
            RowList.Resize(cards, 3, sample.GetComponent<Button>(), sample.transform.parent);
            sample.SetActive(false);
            yield return null;
            EventSystem.current.SetSelectedGameObject(cards[1].gameObject);
            yield return null;

            menu.enabled = false;
            yield return null;
            menu.enabled = true;
            yield return null;
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(cards[1].gameObject));
        }

        [UnityTest]
        public IEnumerator KeysDoNotPressTheScreenBehindAWaitingMenu()
        {
            yield return Select("Settings Button");
            yield return MakeGrid(1, "1");
            yield return ReopenWithWait();
            yield return Press(keyboard.enterKey);
            Assert.That(SettingsPanel.activeSelf, Is.False, "後ろのタイトルの「設定」が押された");
            yield return WaitUntil(() => SelectedName == "1");
        }

        // 遊んでいる間に出すボタンは、ジャンプのキーで押されると困る。
        [UnityTest]
        public IEnumerator ButtonOutsideAMenuIsPressedOnlyByPointer()
        {
            Object.FindAnyObjectByType<UiMenu>().gameObject.SetActive(false);
            GameObject button = AddButton("HUD Button", MakeFrontCanvas());
            JsonUtility.FromJsonOverwrite("{\"role\":0,\"changesWhenSelected\":true}", button.AddComponent<ThemedColor>());
            button.AddComponent<UiSelectableFeel>();
            int count = 0;
            button.GetComponent<Button>().onClick.AddListener(() => count++);
            yield return null;

            yield return MoveMouse(ScreenPoint(button, 0.5f));
            Color accent = UiThemeSettings.Current.GetColor(UiColorRole.Accent);
            yield return WaitUntil(() => button.GetComponent<Image>().color == accent);
            yield return Click();
            Assert.That(count, Is.EqualTo(1));
            yield return Press(keyboard.spaceKey);
            yield return Press(keyboard.enterKey);
            Assert.That(count, Is.EqualTo(1));
            yield return MoveMouse(Vector2.zero);
            yield return WaitUntil(() => button.GetComponent<Image>().color != accent);
        }

        // 「1手戻す」のようなボタンは、決めておいた操作でも押せる。
        [UnityTest]
        public IEnumerator ShortcutPressesAButtonOutsideAMenu()
        {
            InputAction action = FindPlayerAction(item => item.controls.OfType<KeyControl>().Any());
            GameObject button = AddShortcut(action);
            int count = 0;
            button.GetComponent<Button>().onClick.AddListener(() => count++);
            yield return null;

            KeyControl key = action.controls.OfType<KeyControl>().First();
            yield return Press(key);
            Assert.That(count, Is.EqualTo(1));

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(button.transform.parent, false);
            yield return null;
            yield return Press(key);
            Assert.That(count, Is.EqualTo(1), "窓の後ろに隠れている間は押せない");
            window.SetActive(false);
            yield return null;
            yield return Press(key);
            Assert.That(count, Is.EqualTo(2));

            GameTime.SetPaused(true);
            yield return Press(key);
            Assert.That(count, Is.EqualTo(2), "ポーズ中は押せない");
        }

        // 左クリックや指の入った操作を書くと、ボタンを押した分とで2回になりやすい。
        [UnityTest]
        public IEnumerator ShortcutCountsAClickOnlyOnce()
        {
            GameObject button = AddShortcut(FindPlayerAction(item => item.controls.Contains(mouse.leftButton)));
            int count = 0;
            button.GetComponent<Button>().onClick.AddListener(() => count++);
            yield return MoveMouse(EmptyPoint());
            yield return Click();
            Assert.That(count, Is.EqualTo(0), "ほかの所を押した");
            yield return MoveMouse(ScreenPoint(button, 0.5f));
            yield return Click();
            Assert.That(count, Is.EqualTo(1));

            yield return ConnectTouchscreen();
            yield return Tap(EmptyPoint());
            Assert.That(count, Is.EqualTo(1), "指でほかの所を押した");
            yield return Tap(ScreenPoint(button, 0.5f));
            Assert.That(count, Is.EqualTo(2));
        }

        // クイズの答えが塗ってあると、指で遊ぶ人にはもう選んだように見える。
        [UnityTest]
        public IEnumerator SelectionCanBeHiddenUntilAFingerTouches()
        {
            yield return MakeGrid(1, "1", "2");
            GameObject answer = Item("1");
            var image = answer.GetComponent<Image>();
            Color accent = UiThemeSettings.Current.GetColor(UiColorRole.Accent);
            JsonUtility.FromJsonOverwrite("{\"role\":0,\"changesWhenSelected\":true}", answer.AddComponent<ThemedColor>());
            JsonUtility.FromJsonOverwrite("{\"hidesSelectionOnTouch\":true}", answer.AddComponent<UiSelectableFeel>());
            yield return WaitUntil(() => image.color == accent);

            yield return ConnectTouchscreen();
            yield return Tap(EmptyPoint());
            yield return WaitUntil(() => image.color != accent);
            Assert.That(SelectedName, Is.EqualTo("1"), "キーに持ち替えたら、すぐ使える");
            Vector2 point = ScreenPoint(answer, 0.5f);
            input.BeginTouch(1, point, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => image.color == accent);
            input.EndTouch(1, point, queueEventOnly: true, screen: touch);
            yield return WaitUntil(() => image.color != accent);
        }

        // ThemedColor のチェックを外して自分で決めた色は、選んだり外したりしても残る。
        [UnityTest]
        public IEnumerator ColorChosenByHandStaysWhenTheButtonIsSelected()
        {
            yield return MakeGrid(1, "1", "2");
            var image = Item("2").GetComponent<Image>();
            var color = image.gameObject.AddComponent<ThemedColor>();
            JsonUtility.FromJsonOverwrite("{\"changesWhenSelected\":true}", color);
            color.enabled = false;
            image.color = Color.magenta;
            image.gameObject.AddComponent<UiSelectableFeel>();
            foreach (string item in new[] { "2", "1" })
            {
                yield return Press(keyboard.downArrowKey);
                Assert.That(SelectedName, Is.EqualTo(item));
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.That(image.color, Is.EqualTo(Color.magenta));
            }
        }

        // 閉じかけの窓のボタンがもう一度押せると、選んだ強化が2つ付くようなことが起きる。
        [UnityTest]
        public IEnumerator ButtonInAClosingPanelIsPressedOnlyOnce()
        {
            Object.FindAnyObjectByType<UiMenu>().gameObject.SetActive(false);
            yield return MakeGrid(1, "1");
            var panel = menu.gameObject.AddComponent<UiPanelFade>();
            JsonUtility.FromJsonOverwrite("{\"closeSeconds\":1}", panel);
            int count = 0;
            Item("1").GetComponent<Button>().onClick.AddListener(() =>
            {
                count++;
                panel.Close();
            });
            yield return Press(keyboard.enterKey);
            yield return Press(keyboard.enterKey);
            Assert.That(count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SwitchingFullScreenByAltEnterPressesNothing()
        {
            yield return Select("Settings Button");
            input.Press(keyboard.leftAltKey);
            yield return null;
            yield return Press(keyboard.enterKey);
            Assert.That(SettingsPanel.activeSelf, Is.False);
            input.Release(keyboard.leftAltKey);
            yield return null;
            yield return Press(keyboard.enterKey);
            Assert.That(SettingsPanel.activeSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator LongListShowsTheSelectedButton()
        {
            const int Count = 10;
            ScrollRect list = MakeLongList(Count);
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("1"));

            for (int i = 2; i <= Count; i++)
            {
                yield return Press(keyboard.downArrowKey);
                Assert.That(SelectedName, Is.EqualTo(i.ToString()), "スクロールバーは並びに入らない");
                AssertIsVisible(list, i.ToString());
            }

            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("1"));
            AssertIsVisible(list, "1");
        }

        // 買ったボタンが押せなくなったときに一覧が動くと、同じ所をもう一度押しても違うボタンに当たる。
        [UnityTest]
        public IEnumerator LongListStaysWhenTheSelectedButtonIsLocked()
        {
            ScrollRect list = MakeLongList(10);
            yield return null;
            yield return null;
            list.verticalNormalizedPosition = 0.5f;
            yield return null;
            list.content.Find("1").GetComponent<Button>().interactable = false;
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("1"));
            Assert.That(list.verticalNormalizedPosition, Is.EqualTo(0.5f).Within(0.01f));
        }

        // 触れた指は少しずれる。それだけで一覧が動くと、ボタンを押せない。
        [UnityTest]
        public IEnumerator SlippingFingerStillPressesAButtonInALongList()
        {
            EventSystem.current.pixelDragThreshold = 1;
            ScrollRect list = MakeLongList(5);
            Object.Destroy(list.verticalScrollbar.gameObject);
            GameObject button = list.content.Find("1").gameObject;
            int count = 0;
            button.GetComponent<Button>().onClick.AddListener(() => count++);
            yield return ConnectTouchscreen();
            yield return null;

            Vector2 point = ScreenPoint(button, 0.5f);
            yield return Swipe(point, point + new Vector2(0f, Screen.height * 0.018f), 2);
            yield return null;
            Assert.That(count, Is.EqualTo(1));
        }

        private static void AssertIsVisible(ScrollRect list, string item)
        {
            var button = (RectTransform)list.content.Find(item);
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(list.viewport, button);
            Assert.That(bounds.max.y, Is.LessThanOrEqualTo(list.viewport.rect.yMax + 0.1f), $"{item} が上へはみ出している");
            Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(list.viewport.rect.yMin - 0.1f), $"{item} が下へはみ出している");
        }

        private GameObject Item(string name)
        {
            return menu.transform.Find("Items/" + name).gameObject;
        }

        private void Lock(string name)
        {
            Item(name).GetComponent<Button>().interactable = false;
        }

        // 結果の画面のように、開いてしばらく何も受け付けない並びにする。
        private IEnumerator ReopenWithWait()
        {
            menu.enabled = false;
            JsonUtility.FromJsonOverwrite("{\"acceptAfterSeconds\":0.5}", menu);
            menu.enabled = true;
            yield return null;
        }

        private IEnumerator MakeGrid(int columns, params string[] names)
        {
            var root = new GameObject("Test Menu", typeof(RectTransform));
            root.transform.SetParent(MakeFrontCanvas(), false);
            var grid = new GameObject("Items", typeof(RectTransform)).AddComponent<GridLayoutGroup>();
            grid.transform.SetParent(root.transform, false);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            foreach (string name in names)
            {
                AddButton(name, grid.transform);
            }

            menu = root.AddComponent<UiMenu>();
            yield return null;
            yield return null;
        }

        // 高さ100の枠に、高さ50のボタンを縦に並べる。
        private static ScrollRect MakeLongList(int count)
        {
            var root = new GameObject("Test Menu", typeof(RectTransform));
            root.SetActive(false);
            root.transform.SetParent(MakeFrontCanvas(), false);
            root.AddComponent<UiMenu>();

            var list = new GameObject("List", typeof(RectTransform)).AddComponent<ScrollRect>();
            list.transform.SetParent(root.transform, false);
            list.viewport = (RectTransform)list.transform;
            list.viewport.sizeDelta = new Vector2(300f, 100f);
            list.gameObject.AddComponent<UiKeyScroll>();

            var content = new GameObject("Content", typeof(RectTransform)).AddComponent<VerticalLayoutGroup>();
            content.transform.SetParent(list.transform, false);
            content.childControlHeight = false;
            content.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            list.content = (RectTransform)content.transform;
            list.content.pivot = new Vector2(0.5f, 1f);
            for (int i = 1; i <= count; i++)
            {
                ((RectTransform)AddButton(i.ToString(), content.transform).transform).sizeDelta = new Vector2(200f, 50f);
            }

            var bar = new GameObject("Scrollbar", typeof(RectTransform), typeof(Image)).AddComponent<Scrollbar>();
            bar.transform.SetParent(list.transform, false);
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            list.verticalScrollbar = bar;
            root.SetActive(true);
            return list;
        }

        private static Transform MakeFrontCanvas()
        {
            var canvas = new GameObject("Test Canvas", typeof(Canvas), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            return canvas.transform;
        }

        // 使わない操作を消した作品では、調べる相手が無いこともある。
        private static InputAction FindPlayerAction(Func<InputAction, bool> isWanted)
        {
            InputAction action = InputSystem.actions.FindActionMap("Player")?.actions.FirstOrDefault(item =>
                item.type == InputActionType.Button && !item.bindings.Any(binding => binding.isComposite) && isWanted(item));
            if (action == null)
            {
                Assert.Ignore("Player に、調べられる操作が無い");
            }

            return action;
        }

        private static GameObject AddShortcut(InputAction action)
        {
            Object.FindAnyObjectByType<UiMenu>().gameObject.SetActive(false);
            GameObject button = AddButton("Undo Button", MakeFrontCanvas());
            JsonUtility.FromJsonOverwrite($"{{\"actionName\":\"Player/{action.name}\"}}", button.AddComponent<UiShortcut>());
            return button;
        }

        private static GameObject AddButton(string name, Transform parent)
        {
            var button = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            button.transform.SetParent(parent, false);
            return button;
        }
    }
}
