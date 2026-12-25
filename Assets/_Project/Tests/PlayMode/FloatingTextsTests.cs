using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>「+100」のような文字の動きを確かめる。スクリプトごと外した作品では、このファイルも消す。</summary>
    public sealed class FloatingTextsTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator TextRisesDisappearsAndIsReused()
        {
            yield return OpenGame();
            FloatingTexts texts = InTheGame();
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
            FloatingTexts texts = InTheGame();
            texts.Show("+100", Vector3.zero);
            Material material = texts.GetComponentInChildren<TMP_Text>().fontSharedMaterial;
            Assert.That((Color32)material.GetColor(ShaderUtilities.ID_OutlineColor),
                Is.EqualTo((Color32)UiThemeSettings.Current.GetColor(UiColorRole.Background)));
        }

        [UnityTest]
        public IEnumerator TextsAtTheSamePlaceDoNotOverlap()
        {
            yield return OpenGame();
            FloatingTexts texts = InTheGame();
            if (texts.Spacing <= 0f)
            {
                Assert.Ignore("わざと重ねて出している");
            }

            texts.Show("+100", Vector3.zero);
            yield return null;
            texts.Show("+200", Vector3.zero);
            TMP_Text[] labels = texts.GetComponentsInChildren<TMP_Text>();
            Assert.That(labels, Has.Length.EqualTo(2));
            yield return WaitUntil(() => labels[1].transform.localScale.x >= 1f
                && EdgeOf(labels[0], labels[0].bounds.min) >= EdgeOf(labels[1], labels[1].bounds.max));
        }

#if UNITY_EDITOR
        // ボタンと文字だけで作るゲームでは、Canvas の中に置くほうを使う。
        [UnityTest]
        public IEnumerator TextInACanvasRisesFromTheButton()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<FloatingTexts>("Assets/_Project/Prefabs/UI/FloatingTexts.prefab");
            if (prefab == null)
            {
                Assert.Ignore("画面の部品の上に出す文字を使っていない");
            }

            Transform button = Object.FindAnyObjectByType<Button>().transform;
            FloatingTexts texts = Object.Instantiate(prefab, button.GetComponentInParent<Canvas>().rootCanvas.transform);
            texts.Show("+100", button.position);
            var label = texts.GetComponentInChildren<TMP_Text>();
            Assert.That(label.text, Is.EqualTo("+100"));
            Assert.That(label.transform.position.x, Is.EqualTo(button.position.x).Within(1f));
            Assert.That(label.transform.position.y, Is.EqualTo(button.position.y).Within(1f));
            Assert.That(label.raycastTarget, Is.False, "下のボタンを押せる");

            float goal = button.position.y + Screen.height * 0.05f;
            yield return WaitUntil(() => label.transform.position.y > goal);
            yield return WaitUntil(() => !label.gameObject.activeSelf);
        }
#endif

        // Canvas の中に置くほうに替えた作品でも、同じように調べる。
        private static FloatingTexts InTheGame()
        {
            var texts = Object.FindAnyObjectByType<FloatingTexts>();
            if (texts == null)
            {
                Assert.Ignore("遊びのシーンに置いていない");
            }

            return texts;
        }

        private static float EdgeOf(TMP_Text label, Vector3 corner)
        {
            return label.transform.TransformPoint(corner).y;
        }
    }
}
