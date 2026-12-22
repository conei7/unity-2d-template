using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Unity2DTemplate.Tests.EditMode
{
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
        public void SceneTextsFollowTheTheme()
        {
            foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes.Where(entry => entry.enabled))
            {
                var scene = EditorSceneManager.OpenPreviewScene(entry.path);
                try
                {
                    AssertTextsFollowTheTheme(
                        entry.path,
                        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TMP_Text>(true)));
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
                    AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<TMP_Text>(true));
            }
        }

        private static void AssertTextsFollowTheTheme(string place, IEnumerable<TMP_Text> labels)
        {
            foreach (TMP_Text label in labels)
            {
                Assert.That(label.GetComponent<ThemedColor>(), Is.Not.Null, $"{place} の {label.name} の色が設定につながっていない");
                Assert.That(label.GetComponent<ThemedTextSize>(), Is.Not.Null, $"{place} の {label.name} の大きさが設定につながっていない");
            }
        }
    }
}
