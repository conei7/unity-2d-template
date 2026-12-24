using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>仮想のキーボードとマウスで画面を操作するテストの土台。毎回タイトルから始める。</summary>
    public abstract class ScreenTestBase
    {
        private const float LongEnough = 3f;

        protected readonly InputTestFixture input = new InputTestFixture();
        protected Keyboard keyboard;
        protected Mouse mouse;
        private float bgmVolume;
        private float seVolume;
        private float shakeStrength;
        private bool reduceFlash;
        private ScriptableObject catalog;
        private string catalogBefore;

        protected static string SelectedLabel
        {
            get
            {
                GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
                if (selected == null)
                {
                    return "(なし)";
                }

                var row = selected.GetComponentInParent<UiSliderRow>();
                return (row != null ? row.gameObject : selected).GetComponentInChildren<TMP_Text>().text;
            }
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            DisconnectRealDevices();
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync("Title");
            yield return null;
            yield return null;
            bgmVolume = AudioManager.Instance.BgmVolume;
            seVolume = AudioManager.Instance.SeVolume;
            shakeStrength = GameSettings.ShakeStrength;
            reduceFlash = GameSettings.ReduceFlash;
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
            AudioManager.Instance.SetBgmVolume(bgmVolume);
            AudioManager.Instance.SetSeVolume(seVolume);
            GameSettings.ShakeStrength = shakeStrength;
            GameSettings.ReduceFlash = reduceFlash;
            GameSettings.FullScreen = false;
            RestoreCatalog();
            PlayerPrefs.Save();
            Time.timeScale = 1f;
            yield return null;
            input.TearDown();
        }

        protected IEnumerator Press(ButtonControl key)
        {
            input.Press(key);
            yield return null;
            input.Release(key);
            yield return null;
        }

        protected IEnumerator Click()
        {
            input.Press(mouse.leftButton);
            yield return null;
            input.Release(mouse.leftButton);
            yield return null;
        }

        protected IEnumerator MoveMouse(Vector2 point)
        {
            input.Set(mouse.position, point - new Vector2(4f, 0f));
            yield return null;
            input.Set(mouse.position, point);
            yield return null;
            yield return null;
        }

        protected static Vector2 ScreenPoint(GameObject target, float horizontal)
        {
            var rect = (RectTransform)target.transform;
            var local = new Vector2(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, horizontal), rect.rect.center.y);
            return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local));
        }

        /// <summary>クレジットの区切りを増やして、画面に入りきらない長さにする。</summary>
        protected static IEnumerator MakeCreditsLong(ScrollRect scroll)
        {
            CreditSectionView section = Object.FindObjectsByType<CreditSectionView>().First();
            for (int i = 0; i < 10; i++)
            {
                Object.Instantiate(section, scroll.content);
            }

            yield return null;
            yield return null;
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f));
        }

        /// <summary>
        /// 実績の画面を開き、データだけを増やして、画面に入りきらない数にする。
        /// 使い終わったら <see cref="RestoreCatalog"/> で戻す。
        /// </summary>
        protected IEnumerator OpenAchievementsWithManyItems(int count)
        {
            yield return SceneManager.LoadSceneAsync("Achievements");
            yield return null;
            FillCatalog(Resources.FindObjectsOfTypeAll<AchievementCatalog>().First(), "title", count);
            Object.FindAnyObjectByType<AchievementsPanelController>().Refresh();
            yield return null;
            yield return null;
        }

        /// <summary>一覧のデータを、番号の付いた項目だけにする。テストが終わると元に戻る。</summary>
        protected void FillCatalog(ScriptableObject target, string nameField, int count)
        {
            catalog = target;
            catalogBefore = JsonUtility.ToJson(target);
            string items = string.Join(",", Enumerable.Range(1, count)
                .Select(number => $"{{\"id\":\"test_{number}\",\"{nameField}\":\"項目{number}\"}}"));
            JsonUtility.FromJsonOverwrite($"{{\"definitions\":[{items}]}}", target);
        }

        protected void RestoreCatalog()
        {
            if (catalog != null)
            {
                JsonUtility.FromJsonOverwrite(catalogBefore, catalog);
                catalog = null;
            }
        }

        protected static IEnumerator WaitUntil(System.Func<bool> condition)
        {
            float limit = Time.realtimeSinceStartup + LongEnough;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(limit), "時間内に終わらなかった");
                yield return null;
            }
        }

        protected IEnumerator WaitForScene(string sceneName)
        {
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == sceneName && !ScreenFader.IsLeaving);
            yield return null;
            yield return null;
        }
    }
}
