using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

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
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync("Title");
            yield return null;
            yield return null;
            bgmVolume = AudioManager.Instance.BgmVolume;
            seVolume = AudioManager.Instance.SeVolume;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            AudioManager.Instance.SetBgmVolume(bgmVolume);
            AudioManager.Instance.SetSeVolume(seVolume);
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
