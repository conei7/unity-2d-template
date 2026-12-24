using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>見た目の設定が全部の画面に届いているかと、文字の読みやすさを確かめる。</summary>
    public sealed class UiThemeTests
    {
        private const float ReadableRatio = 4.5f;

        private static IEnumerable<TestCaseData> TextPairs()
        {
            var pairs = new[]
            {
                (UiColorRole.Text, UiColorRole.Background),
                (UiColorRole.Text, UiColorRole.Panel),
                (UiColorRole.SubText, UiColorRole.Background),
                (UiColorRole.SubText, UiColorRole.Panel),
                (UiColorRole.OnAccent, UiColorRole.Accent),
                (UiColorRole.Accent, UiColorRole.Background),
                (UiColorRole.Text, UiColorRole.Line)
            };

            foreach (string guid in AssetDatabase.FindAssets("t:UiTheme"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                foreach ((UiColorRole front, UiColorRole back) in pairs)
                {
                    yield return new TestCaseData(path, front, back)
                        .SetName($"{System.IO.Path.GetFileNameWithoutExtension(path)}: {front} on {back} is readable");
                }
            }
        }

        [TestCaseSource(nameof(TextPairs))]
        public void TextColorsAreReadable(string themePath, UiColorRole front, UiColorRole back)
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(themePath);
            float ratio = UiTheme.ContrastRatio(theme.GetColor(front), theme.GetColor(back));
            TestContext.WriteLine($"{theme.name} {front}/{back} = {ratio:F2}");
            Assert.That(ratio, Is.GreaterThanOrEqualTo(ReadableRatio));
        }

        [Test]
        public void ThemeSettingsPointToATheme()
        {
            Assert.That(UiThemeSettings.Instance, Is.Not.Null, "Resources/UiThemeSettings.asset がない");
            Assert.That(UiThemeSettings.Current, Is.Not.Null, "使う見た目が選ばれていない");
        }

        [Test]
        public void SpritesCanFollowTheThemeToo()
        {
            var target = new GameObject("Sprite", typeof(SpriteRenderer));
            target.AddComponent<ThemedColor>();
            Color painted = target.GetComponent<SpriteRenderer>().color;
            Object.DestroyImmediate(target);
            Assert.That(painted, Is.EqualTo(UiThemeSettings.Current.GetColor(UiColorRole.Text)));
        }

        [Test]
        public void SceneTextsFollowTheTheme()
        {
            foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes.Where(entry => entry.enabled))
            {
                var scene = EditorSceneManager.OpenPreviewScene(entry.path);
                try
                {
                    AssertTextsFollowTheTheme(
                        entry.path,
                        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TextMeshProUGUI>(true)));
                }
                finally
                {
                    EditorSceneManager.ClosePreviewScene(scene);
                }
            }
        }

        [Test]
        public void PrefabTextsFollowTheTheme()
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs" });
            foreach (string path in guids.Select(AssetDatabase.GUIDToAssetPath))
            {
                AssertTextsFollowTheTheme(
                    path,
                    AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<TextMeshProUGUI>(true));
            }
        }

        // 画面の文字だけを調べる。ゲームの世界に置く文字（TextMeshPro）は、大きさの単位が違うので対象にしない。
        // 点数のような大きな文字は、ThemedTextSize を付けずに自分で決めてよい。
        private static void AssertTextsFollowTheTheme(string place, IEnumerable<TextMeshProUGUI> labels)
        {
            float smallest = UiThemeSettings.Current.GetSize(UiTextSize.Small);
            foreach (TextMeshProUGUI label in labels)
            {
                Assert.That(label.GetComponent<ThemedColor>(), Is.Not.Null,
                    $"{place} の {label.name} に ThemedColor が無い。自分で決めた色にするときは、付けてからチェックを外す");
                Assert.That(label.GetComponent<ThemedTextSize>() != null || label.fontSize >= smallest, Is.True,
                    $"{place} の {label.name} の文字が小さい。ThemedTextSize を付けるか、{smallest} 以上にする");
            }
        }
    }
}
