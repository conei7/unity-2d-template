using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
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
        /// Build Settings に入れたシーンの名前。シーンを足せば、全部の画面を回るテストの相手も増える。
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

            // テストの間に Unity の窓からほかの窓へ移っても、画面の操作が止まらないようにする。
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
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

        /// <summary>項目を直接選ぶ。スライダーは行の名前で選ぶ。</summary>
        protected static IEnumerator Select(string objectName)
        {
            GameObject target = GameObject.Find(objectName);
            Assert.That(target, Is.Not.Null, $"{objectName} が画面にない");
            EventSystem.current.SetSelectedGameObject(target.GetComponentInChildren<Selectable>().gameObject);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo(objectName));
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
            GameObject target = GameObject.Find(objectName);
            Assert.That(target, Is.Not.Null, $"{objectName} が画面にない");
            yield return Tap(ScreenPoint(target, 0.5f));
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
        /// </summary>
        protected static IEnumerator TakePictures(string name)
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

        protected static IEnumerator WaitUntil(System.Func<bool> condition, float seconds = EnoughSeconds)
        {
            float limit = Time.realtimeSinceStartup + seconds;
            int lastFrame = Time.frameCount + EnoughFrames;
            while (!condition())
            {
                bool hasTime = Time.realtimeSinceStartup < limit || Time.frameCount < lastFrame;
                Assert.That(hasTime, Is.True, "時間内に終わらなかった");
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

        protected static IEnumerator WaitForSettingsToClose()
        {
            yield return WaitUntil(() => !SettingsPanel.activeSelf);
        }
    }
}
