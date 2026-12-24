using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>
    /// 仮想のキーボード・マウス・ゲームパッド・指で画面を操作するテストの土台。
    /// 毎回、記録も設定も初めの状態にして、タイトルから始める。
    /// 画面の文字は作品ごとに変わるので、項目はシーンでの名前で見分ける。
    /// PlayMode のテストは、画面を使わないものも含めて全部これを継ぐ。継がないと InputSystem.actions が空になり、
    /// ゲームのスクリプトがエラーを出す。
    /// </summary>
    public abstract class ScreenTestBase
    {
        /// <summary>遊びのシーンの名前。作品で変えたら、ここだけ直す。</summary>
        protected const string GameScene = "Game";

        // 遅いパソコンや、読み込みで画面が固まったときに誤って失敗しないように、秒数とフレーム数の両方を待つ。
        private const float EnoughSeconds = 3f;
        private const int EnoughFrames = 60;

        private const string PictureFolder = "Logs/Screens";

        // 高さ1080の画面での長さ。横向きのスマホ（高さ360）では40になる。
        private const float FingerSize = 120f;

        // 写真を撮る間だけ、画面の部品をゲームの絵より手前に描く。
        private const int PictureOrder = 1000;

        // 16:9、21:9、4:3 の順。
        private static readonly Vector2Int[] PictureSizes =
        {
            new Vector2Int(1920, 1080),
            new Vector2Int(2520, 1080),
            new Vector2Int(1440, 1080)
        };

        protected readonly InputTestFixture input = new InputTestFixture();
        protected Keyboard keyboard;
        protected Mouse mouse;
        protected Gamepad pad;
        protected Touchscreen touch;
        private ScriptableObject catalog;
        private string catalogBefore;

        /// <summary>
        /// Scene List に入れたシーンの名前。シーンを足せば、全部の画面を回るテストの相手も増える。
        /// テストを動かす仮のシーンも一覧に混ざることがある。開くと全部のテストが最初から重なって走るので除く。
        /// </summary>
        internal static IEnumerable<string> SceneNames =>
            Enumerable.Range(0, SceneManager.sceneCountInBuildSettings)
                .Select(index => Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(index)))
                .Where(name => !name.StartsWith("InitTestScene"));

        /// <summary>選んでいる項目の名前。スライダーなら行の名前。</summary>
        protected static string SelectedName
        {
            get
            {
                GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
                if (selected == null || !selected.activeInHierarchy)
                {
                    return "(なし)";
                }

                var row = selected.GetComponentInParent<UiSliderRow>();
                return row != null ? row.name : selected.name;
            }
        }

        protected static SettingsMenuController Settings => Object.FindAnyObjectByType<SettingsMenuController>();

        protected static GameObject SettingsPanel => Settings.transform.Find("Settings Panel").gameObject;

        protected static ConfirmationDialog Dialog => Object.FindAnyObjectByType<ConfirmationDialog>();

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            DisconnectRealDevices();
            input.Setup();

            // 前のテストで使った道具や選んだ項目が残ると、流す順番で結果が変わる。
            UiInput.ResetState();
            UiMenu.ForgetLastItems();

            // テストの間に Unity の窓からほかの窓へ移っても、画面の操作が止まらないようにする。
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            StopEditorInput();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            GameProfile.DeleteAll();
            yield return Open("Title");
            AudioManager.Instance.SetBgmVolume(0.5f);
            AudioManager.Instance.SetSeVolume(0.5f);
            GameSettings.ShakeStrength = 1f;
            GameSettings.ReduceFlash = false;
            GameSettings.FullScreen = false;
        }

        // 入力の設定を変えると、Editor の窓のための入力の更新が動き出す。
        // そのままだと、シーンが替わる間だけ本物の入力を見に行き、画面に出したスティックとボタンがエラーを出す。
        private static void StopEditorInput()
        {
            const BindingFlags Hidden = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic;
            object manager = typeof(InputSystem).GetProperty("manager", Hidden)?.GetValue(null);
            manager?.GetType().GetField("m_UpdateMask", Hidden)?.SetValue(manager, InputUpdateType.Dynamic);
        }

        // この土台を使わないテストが先にシーンを開くと、画面の操作が本物のキーボードやマウスにつながったまま残る。
        // つなぎを切らずに仮想の物へ替えると、関係の無いテストまで失敗する。
        private static void DisconnectRealDevices()
        {
            foreach (InputActionAsset asset in Resources.FindObjectsOfTypeAll<InputActionAsset>())
            {
                foreach (InputActionMap map in asset.actionMaps)
                {
                    map.Dispose();
                }
            }
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            RestoreCatalog();
            yield return null;

            // 入力を片付けたあとの空き時間に、ゲームのスクリプトが動いてエラーを出さないようにする。
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                root.SetActive(false);
            }

            // 音を聞く物が1つも無いと、次のシーンが開くまで Unity が毎フレーム知らせを出す。
            new GameObject("Audio Listener", typeof(AudioListener));
            input.TearDown();
        }

        /// <summary>シーンを直接開く。</summary>
        protected static IEnumerator Open(string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName);
            yield return null;
            yield return null;
        }

        /// <summary>遊びのシーンを、ポーズできる状態になるまで待って開く。</summary>
        protected static IEnumerator OpenGame()
        {
            yield return Open(GameScene);
            yield return WaitUntil(() => Settings.CanOpen, 10f);
        }

        /// <summary>結果の画面のように、開いてしばらく何も受け付けない画面が動き出すまで待つ。</summary>
        protected static IEnumerator WaitForInput()
        {
            for (float waited = 0f; waited < 0.7f; waited += GameTime.RealDeltaTime)
            {
                yield return null;
            }
        }

        /// <summary>キーを使わずに設定を開く。</summary>
        protected static IEnumerator OpenSettings()
        {
            Settings.Open();
            yield return null;
            yield return null;
        }

        /// <summary>設定にその行があるか。使わない行を消した作品でも、残りの行のテストが通るようにする。</summary>
        protected static bool HasSettingsRow(string objectName)
        {
            return SettingsPanel.GetComponentsInChildren<Transform>(true).Any(item => item.name == objectName);
        }

        /// <summary>項目を直接選ぶ。スライダーは行の名前で選ぶ。</summary>
        protected static IEnumerator Select(string objectName)
        {
            EventSystem.current.SetSelectedGameObject(Find(objectName).GetComponentInChildren<Selectable>().gameObject);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo(objectName));
        }

        // ポーズの後ろの遊びの画面にも、同じ名前のボタンがあるかもしれない。手前に開いた並びの中を先に探す。
        private static GameObject Find(string objectName)
        {
            Transform item = UiMenu.Front != null
                ? UiMenu.Front.GetComponentsInChildren<Transform>().FirstOrDefault(child => child.name == objectName)
                : null;
            GameObject target = item != null ? item.gameObject : GameObject.Find(objectName);
            Assert.That(target, Is.Not.Null, $"{objectName} が画面にない");
            return target;
        }

        // 遊んでいる途中でつないだときと同じように、画面が開いてから足す。
        protected IEnumerator ConnectGamepad()
        {
            pad = InputSystem.AddDevice<Gamepad>();
            yield return null;
        }

        protected IEnumerator ConnectTouchscreen()
        {
            touch = InputSystem.AddDevice<Touchscreen>();
            yield return null;
        }

        protected IEnumerator Press(ButtonControl key)
        {
            input.Press(key);
            yield return null;
            input.Release(key);
            yield return null;
        }

        protected IEnumerator PushStick(Vector2 direction)
        {
            input.Set(pad.leftStick, direction);
            yield return null;
            input.Set(pad.leftStick, Vector2.zero);
            yield return null;
        }

        protected IEnumerator Click()
        {
            yield return Press(mouse.leftButton);
        }

        protected IEnumerator MoveMouse(Vector2 point)
        {
            input.Set(mouse.position, point - new Vector2(4f, 0f));
            yield return null;
            input.Set(mouse.position, point);
            yield return null;
            yield return null;
        }

        protected IEnumerator Tap(string objectName)
        {
            yield return Tap(ScreenPoint(Find(objectName), 0.5f));
        }

        protected IEnumerator Tap(Vector2 point)
        {
            input.BeginTouch(1, point, queueEventOnly: true, screen: touch);
            yield return null;
            input.EndTouch(1, point, queueEventOnly: true, screen: touch);
            yield return null;
            yield return null;
        }

        /// <summary>指で払う。押し続けると繰り返す操作では、steps を減らして速く払う。</summary>
        protected IEnumerator Swipe(Vector2 from, Vector2 to, int steps = 8)
        {
            input.BeginTouch(1, from, queueEventOnly: true, screen: touch);
            yield return null;
            for (int i = 1; i <= steps; i++)
            {
                input.MoveTouch(1, Vector2.Lerp(from, to, i / (float)steps), (to - from) / steps, queueEventOnly: true, screen: touch);
                yield return null;
            }

            input.EndTouch(1, to, queueEventOnly: true, screen: touch);
            yield return null;
        }

        /// <summary>指で上へ何度も払って、一番下まで送る。</summary>
        protected IEnumerator SwipeToBottom(ScrollRect scroll)
        {
            Vector2 middle = ScreenPoint(scroll.viewport.gameObject, 0.5f);
            var stroke = new Vector2(0f, Screen.height * 0.2f);
            scroll.verticalNormalizedPosition = 1f;
            yield return Swipe(middle - stroke, middle + stroke);
            Assert.That(scroll.verticalNormalizedPosition, Is.LessThan(0.95f), "指の動きについてこない");
            for (int i = 0; i < 20 && scroll.verticalNormalizedPosition > 0.01f; i++)
            {
                yield return Swipe(middle - stroke, middle + stroke);
            }

            Assert.That(scroll.verticalNormalizedPosition, Is.LessThanOrEqualTo(0.01f));
        }

        /// <summary>ボタンなどが何も無い所。</summary>
        protected static Vector2 EmptyPoint()
        {
            const int Steps = 20;
            var hits = new List<RaycastResult>();
            for (int i = 0; i < Steps * Steps; i++)
            {
                var point = new Vector2(
                    Screen.width * (i % Steps + 0.5f) / Steps,
                    Screen.height * (i / Steps + 0.5f) / Steps);
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, hits);
                if (hits.All(hit => hit.gameObject.GetComponentInParent<Selectable>() == null))
                {
                    return point;
                }
            }

            Assert.Ignore("画面に空いている所が無い");
            return default;
        }

        protected static Vector2 ScreenPoint(GameObject target, float horizontal)
        {
            var rect = (RectTransform)target.transform;
            var local = new Vector2(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, horizontal), rect.rect.center.y);
            return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local));
        }

        /// <summary>
        /// 今の画面を、形の違う3つの窓で開いたときの写真に撮り、Logs/Screens に入れる。
        /// 遊びのテストの途中で呼ぶと、その場面が残る。
        /// check を渡すと、それぞれの形に並べたところで呼ぶ。
        /// </summary>
        protected static IEnumerator TakePictures(string name, System.Action<string> check = null)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                yield break;
            }

            // 窓の大きさは変えられないので、画面の部品もカメラに写して、決めた大きさの絵に描く。
            Camera camera = Camera.main;
            Canvas[] canvases = Object.FindObjectsByType<Canvas>()
                .Where(canvas => canvas.isRootCanvas && canvas.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            int[] layers = canvases.Select(canvas => canvas.sortingLayerID).ToArray();
            foreach (Canvas canvas in canvases)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.sortingLayerID = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
                canvas.sortingOrder += PictureOrder;
            }

            foreach (Vector2Int size in PictureSizes)
            {
                var target = new RenderTexture(size.x, size.y, 24);
                camera.targetTexture = target;
                yield return null;
                yield return null;
                camera.Render();
                SavePicture(target, $"{PictureFolder}/{name}-{size.x}x{size.y}.png");
                check?.Invoke($"{name}（{size.x}×{size.y}）");
                camera.targetTexture = null;
                target.Release();
                Object.Destroy(target);
            }

            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i].renderMode = RenderMode.ScreenSpaceOverlay;
                canvases[i].sortingLayerID = layers[i];
                canvases[i].sortingOrder -= PictureOrder;
            }

            yield return null;
        }

        private static void SavePicture(RenderTexture target, string path)
        {
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            RenderTexture.active = target;
            picture.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
            RenderTexture.active = null;
            Directory.CreateDirectory(PictureFolder);
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.Destroy(picture);
        }

        /// <summary>一覧のデータを、番号の付いた項目だけにする。テストが終わると元に戻る。</summary>
        protected void FillCatalog(ScriptableObject target, string nameField, int count)
        {
            RestoreCatalog();
            catalog = target;
            catalogBefore = JsonUtility.ToJson(target);
            // テストの途中で Play を止めても、仮の項目が残らないようにする。
            Application.quitting += RestoreCatalog;
            string items = string.Join(",", Enumerable.Range(1, count)
                .Select(number => $"{{\"id\":\"test_{number}\",\"{nameField}\":\"項目{number}\"}}"));
            JsonUtility.FromJsonOverwrite($"{{\"definitions\":[{items}]}}", target);
        }

        protected void RestoreCatalog()
        {
            Application.quitting -= RestoreCatalog;
            if (catalog != null)
            {
                JsonUtility.FromJsonOverwrite(catalogBefore, catalog);
                catalog = null;
            }
        }

        /// <summary>条件が成り立つまで待つ。待ちきれなければ、どの行で待っていたかを出して失敗にする。</summary>
        protected static IEnumerator WaitUntil(
            System.Func<bool> condition, float seconds = EnoughSeconds,
            [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            float limit = Time.realtimeSinceStartup + seconds;
            int lastFrame = Time.frameCount + EnoughFrames;
            while (!condition())
            {
                bool hasTime = Time.realtimeSinceStartup < limit || Time.frameCount < lastFrame;
                Assert.That(hasTime, Is.True, $"時間内に終わらなかった（{Path.GetFileName(file)} の {line} 行目）");
                yield return null;
            }
        }

        protected static IEnumerator WaitForScene(string sceneName)
        {
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == sceneName && !ScreenFader.IsLeaving);
            yield return null;
            yield return null;
        }

        protected static IEnumerator WaitForSettingsToOpen()
        {
            yield return WaitUntil(() => SettingsPanel.activeSelf && SettingsPanel.GetComponent<CanvasGroup>().alpha >= 1f);
        }

        /// <summary>設定かポーズが閉じて、止めたゲームが動き出すまで待つ。</summary>
        protected static IEnumerator WaitForSettingsToClose()
        {
            yield return WaitUntil(() => !SettingsPanel.activeSelf && !GameTime.IsPaused);
        }

        /// <summary>
        /// 出ているボタンや行が、画面からはみ出さず、画面の下の案内にも重ならないことを確かめる。長い一覧の中の物は調べない。
        /// 画面の形で変わるので、<see cref="TakePictures"/> に渡して呼ぶ。
        /// </summary>
        protected static void AssertOnScreen(string place)
        {
            UiHelpFooter[] footers = Object.FindObjectsByType<UiHelpFooter>();
            foreach (Selectable target in Object.FindObjectsByType<Selectable>())
            {
                Canvas canvas = RootCanvasOf(target);
                if (canvas.renderMode == RenderMode.WorldSpace || target.GetComponentInParent<ScrollRect>() != null)
                {
                    continue;
                }

                Rect screen = ((RectTransform)canvas.transform).rect;
                Rect area = AreaOnCanvas((RectTransform)target.transform, Vector4.zero);
                bool fits = area.xMin >= screen.xMin - 1f && area.xMax <= screen.xMax + 1f
                    && area.yMin >= screen.yMin - 1f && area.yMax <= screen.yMax + 1f;
                Assert.That(fits, Is.True, $"{place} の {target.name} が画面からはみ出している");

                bool hidesFooter = target.GetComponentInParent<UiMenu>() != null && footers.Any(footer =>
                    RootCanvasOf(footer) == canvas && area.Overlaps(AreaOnCanvas((RectTransform)footer.transform, Vector4.zero)));
                Assert.That(hidesFooter, Is.False, $"{place} の {target.name} が画面の下の案内に重なっている");
            }
        }

        /// <summary>
        /// 押す所が指より大きく、重なっていないことを確かめる。
        /// 途中で開くパネルは、自分のテストで開いてから、その中の Selectable を渡して呼ぶ。
        /// </summary>
        // 「1手戻す」や鍵の付いたステージのように、今は押せない物も調べる。押さないゲージに使った Slider は除く。
        protected static void AssertFingerSized(string place, IEnumerable<Component> targets)
        {
            var areas = new List<(string name, Rect area)>();
            // Button に On-Screen Button を付けた物は、同じ物が2回渡ってくる。
            foreach (Component target in targets
                         .Where(target => !(target is Scrollbar) && !(target is Slider { interactable: false }))
                         .GroupBy(target => target.gameObject).Select(same => same.First()))
            {
                Rect area = TouchArea(place, target);
                Assert.That(area.width, Is.GreaterThanOrEqualTo(FingerSize), $"{place} の {target.name} の幅");
                Assert.That(area.height, Is.GreaterThanOrEqualTo(FingerSize), $"{place} の {target.name} の高さ");
                area = VisiblePart(place, target, area);
                if (area.width <= 0f || area.height <= 0f)
                {
                    continue;
                }

                foreach ((string name, Rect other) in areas)
                {
                    Assert.That(area.Overlaps(other), Is.False, $"{place} の {target.name} と {name} の押す所が重なっている");
                }

                areas.Add((target.name, area));
            }
        }

        // 見た目より広げた分も含めた、指が反応する範囲。
        private static Rect TouchArea(string place, Component target)
        {
            var graphic = target.GetComponent<Graphic>();
            Assert.That(graphic, Is.Not.Null,
                $"{place} の {target.name} に、指が反応する絵が付いていない。Prefabs/UI の SliderRow や ToggleRow を使う。"
                + "見せるだけのゲージなら Interactable をオフにする");
            return AreaOnCanvas(graphic.rectTransform, graphic.raycastPadding);
        }

        // 長い一覧の中のボタンは、枠の外へはみ出した分が隠れていて押せない。全部隠れていれば大きさ0を返す。
        private static Rect VisiblePart(string place, Component target, Rect area)
        {
            var list = target.GetComponentInParent<ScrollRect>(true);
            if (list == null || list.viewport == null)
            {
                return area;
            }

            Vector4 padding = list.viewport.TryGetComponent(out RectMask2D mask) ? mask.padding : Vector4.zero;
            Rect view = AreaOnCanvas(list.viewport, padding);
            Rect look = AreaOnCanvas((RectTransform)target.transform, Vector4.zero);
            Assert.That(list.horizontal || (look.xMin >= view.xMin && look.xMax <= view.xMax), Is.True,
                $"{place} の {target.name} が一覧の枠から横へはみ出している。列を減らすか、一覧の幅を広げる");
            Vector2 min = Vector2.Max(area.min, view.min);
            Vector2 max = Vector2.Max(Vector2.Min(area.max, view.max), min);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private static Canvas RootCanvasOf(Component target) => target.GetComponentInParent<Canvas>(true).rootCanvas;

        // 画面の大きさによらず高さ1080の長さで返す。
        private static Rect AreaOnCanvas(RectTransform target, Vector4 padding)
        {
            Rect rect = target.rect;
            Matrix4x4 toCanvas = RootCanvasOf(target).transform.worldToLocalMatrix * target.localToWorldMatrix;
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
