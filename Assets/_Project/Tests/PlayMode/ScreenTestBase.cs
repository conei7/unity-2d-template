using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using TMPro;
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
            ResetGame();

            // テストの間に Unity の窓からほかの窓へ移っても、画面の操作が止まらないようにする。
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            StopEditorInput();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            GameProfile.DeleteAll();
            yield return Open("Title");
            RunStartMethods(RuntimeInitializeLoadType.AfterSceneLoad);
            AudioManager.Instance.SetBgmVolume(0.5f);
            AudioManager.Instance.SetSeVolume(0.5f);
            GameSettings.ShakeStrength = 1f;
            GameSettings.ReduceFlash = false;
            GameSettings.FullScreen = false;
        }

        // 作品で足した物も、Play を始めたときと同じ状態に戻す。前のテストで進んだ面の番号などを持ち越さない。
        private static void ResetGame()
        {
            var probe = new GameObject("Probe");
            Object.DontDestroyOnLoad(probe);
            foreach (GameObject root in probe.scene.GetRootGameObjects())
            {
                if (root == probe || root.GetComponentsInChildren<MonoBehaviour>(true)
                        .Any(item => item != null && IsFromTheGame(item.GetType())))
                {
                    Object.DestroyImmediate(root);
                }
            }

            RunStartMethods(RuntimeInitializeLoadType.SubsystemRegistration);
            RunStartMethods(RuntimeInitializeLoadType.AfterAssembliesLoaded);
            RunStartMethods(RuntimeInitializeLoadType.BeforeSplashScreen);
            RunStartMethods(RuntimeInitializeLoadType.BeforeSceneLoad);
        }

        // Play を始めたときに Unity が自動で呼ぶメソッドを、作品の分だけ呼び直す。
        private static void RunStartMethods(RuntimeInitializeLoadType timing)
        {
            const BindingFlags Declared =
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (MethodInfo method in typeof(GameTime).Assembly.GetTypes().Where(IsFromTheGame)
                         .SelectMany(type => type.GetMethods(Declared)))
            {
                if (method.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>()?.loadType == timing)
                {
                    method.Invoke(null, null);
                }
            }
        }

        // ひな形のコードは、上の SetUp が1つずつ戻している。作品のテストで触る GameResult と StageProgress は、ここで一緒に戻す。
        // その機能を消した作品でもコンパイルできるように、名前で見分ける。
        private static bool IsFromTheGame(System.Type type)
        {
            return type.Assembly == typeof(GameTime).Assembly && (type.Name is "GameResult" or "StageProgress"
                || (type.Namespace != typeof(GameTime).Namespace && type.Namespace != typeof(GameProfile).Namespace));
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
            Time.captureDeltaTime = 0f;
            RestoreCatalog();
            yield return null;

            // ここで消し切る。次のテストの途中で消えると、元に戻した値や記録を OnDestroy がまた変える。
            // ためた実績の通知は、出す物が消えると残るので、先に記録ごと消す。
            GameProfile.DeleteAll();
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                Object.DestroyImmediate(root);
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
            yield return WaitForPlay();
        }

        /// <summary>
        /// 遊びが始まって、ポーズできるようになるまで待つ。
        /// 難しさなどを選ぶ窓が初めに出る作品では、待つ前に、窓があれば閉じる処理をここへ足す。
        /// ほかの画面でも呼ばれる。
        /// </summary>
        protected static IEnumerator WaitForPlay()
        {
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

        /// <summary>
        /// その物が今の画面に出ているか。窓の中の物は "UI Canvas/Fail Panel/Retry Button" のように道すじで渡す。
        /// GameObject.Find に3段より長い道すじを渡すと、消してある物まで返ってくる。
        /// </summary>
        protected static bool IsShown(string path)
        {
            GameObject target = GameObject.Find(path);
            return target != null && target.activeInHierarchy;
        }

        /// <summary>今の画面に出ている文字。"UI Canvas/Score" のように道すじで渡す。ボタンなら中の文字が返る。</summary>
        protected static string TextOf(string path)
        {
            Assert.That(IsShown(path), Is.True, $"{path} が画面に出ていない");
            return GameObject.Find(path).GetComponentInChildren<TMP_Text>().text;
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
            Camera view = target.GetComponentInParent<BaseRaycaster>().eventCamera;
            return RectTransformUtility.WorldToScreenPoint(view, rect.TransformPoint(local));
        }

        /// <summary>
        /// 今の画面を、形の違う3つの窓で開いたときの写真に撮り、Logs/Screens に入れる。
        /// 遊びのテストの途中で呼ぶと、その場面が残る。
        /// 窓が開く途中や色が変わる途中が写らないように、少し待ってから撮る。動いている途中を撮るなら waitSeconds を 0 にする。
        /// check を渡すと、それぞれの形に並べたところで呼ぶ。
        /// </summary>
        protected static IEnumerator TakePictures(
            string name, System.Action<string> check = null, float waitSeconds = 0.5f)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                yield break;
            }

            // 1コマの長さを決めて遊びを流すテストでは、本物の時計で待つ間に遊びだけが何秒も先へ進む。
            float frameSeconds = Time.captureDeltaTime;
            Time.captureDeltaTime = 0f;
            yield return new WaitForSecondsRealtime(waitSeconds);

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

            // 3枚とも同じ場面が写るように、写真を書き込む間はゲームの時間を進めない。
            Time.captureDeltaTime = 1f / 60f;
            try
            {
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
            }
            finally
            {
                Time.captureDeltaTime = frameSeconds;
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
            string items = string.Join(",", Enumerable.Range(1, count)
                .Select(number => $"{{\"id\":\"test_{number}\",\"{nameField}\":\"項目{number}\"}}"));
            ChangeCatalog(target, $"{{\"definitions\":[{items}]}}");
        }

        /// <summary>データの欄を、JSON に書いた分だけ替える。テストが終わると元に戻る。</summary>
        protected void ChangeCatalog(ScriptableObject target, string json)
        {
            RestoreCatalog();
            catalog = target;
            catalogBefore = JsonUtility.ToJson(target);
            // テストの途中で Play を止めても、仮の項目が残らないようにする。
            Application.quitting += RestoreCatalog;
            JsonUtility.FromJsonOverwrite(json, target);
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
            foreach (Selectable target in Object.FindObjectsByType<Selectable>().Where(HasPlaceOnScreen))
            {
                Canvas canvas = RootCanvasOf(target);
                if (target.GetComponentInParent<ScrollRect>() != null)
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
        // 「1手戻す」や鍵の付いたステージのように、今は押せない物も調べる。
        protected static void AssertFingerSized(string place, IEnumerable<Component> targets)
        {
            var areas = new List<(string name, Rect area)>();
            // Button に On-Screen Button を付けた物は、同じ物が2回渡ってくる。
            foreach (Component target in targets
                         .Where(target => !(target is Scrollbar) && HasPlaceOnScreen(target))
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
            Assert.That(graphic.raycastTarget, Is.True,
                $"{place} の {target.name} は Raycast Target がオフなので、マウスでも指でも押せない");
            Assert.That(target.GetComponentInParent<Canvas>(true).GetComponent<GraphicRaycaster>(), Is.Not.Null,
                $"{place} の {target.name} の Canvas に Graphic Raycaster が無いので、マウスでも指でも押せない");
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

        // 見せるだけのゲージと、ゲームの世界に置いた Canvas の中の物は、画面での場所と大きさを調べない。
        private static bool HasPlaceOnScreen(Component target)
        {
            return !(target is Slider { interactable: false }) && RootCanvasOf(target).renderMode != RenderMode.WorldSpace;
        }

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
