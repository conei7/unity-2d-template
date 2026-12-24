using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>「+100」のような文字の動きを確かめる。遊びのシーンから外した作品では、このファイルごと消す。</summary>
    public sealed class FloatingTextsTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator TextRisesDisappearsAndIsReused()
        {
            yield return OpenGame();
            var texts = Object.FindAnyObjectByType<FloatingTexts>();
            GameTime.HitStop(30f);
            texts.Show("+100", Vector3.zero);
            var label = texts.GetComponentInChildren<TMP_Text>();
            Assert.That(label.text, Is.EqualTo("+100"));
            float start = label.transform.position.y;
            yield return WaitUntil(() => label.transform.position.y > start + 0.01f);

            GameTime.SetPaused(true);
            float paused = label.transform.position.y;
            yield return null;
            yield return null;
            Assert.That(label.transform.position.y, Is.EqualTo(paused), "ポーズ中は止まる");
            GameTime.SetPaused(false);
            yield return WaitUntil(() => !label.gameObject.activeSelf);

            texts.Show("+200", Vector3.one);
            Assert.That(label.gameObject.activeSelf, Is.True, "出し終えた文字を使い回す");
            Assert.That(label.text, Is.EqualTo("+200"));
        }

        [UnityTest]
        public IEnumerator OutlineFollowsTheTheme()
        {
            yield return OpenGame();
            var texts = Object.FindAnyObjectByType<FloatingTexts>();
            texts.Show("+100", Vector3.zero);
            Material material = texts.GetComponentInChildren<TMP_Text>().fontSharedMaterial;
            Assert.That((Color32)material.GetColor(ShaderUtilities.ID_OutlineColor),
                Is.EqualTo((Color32)UiThemeSettings.Current.GetColor(UiColorRole.Background)));
        }

        [UnityTest]
        public IEnumerator TextsAtTheSamePlaceDoNotOverlap()
        {
            yield return OpenGame();
            var texts = Object.FindAnyObjectByType<FloatingTexts>();
            texts.Show("+100", Vector3.zero);
            yield return null;
            texts.Show("+200", Vector3.zero);
            Renderer[] labels = texts.GetComponentsInChildren<Renderer>();
            Assert.That(labels, Has.Length.EqualTo(2));
            yield return WaitUntil(() => labels[1].transform.localScale.x >= 1f
                && labels[0].bounds.min.y >= labels[1].bounds.max.y);
        }
    }
}
