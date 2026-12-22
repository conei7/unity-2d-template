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
        private const string TitleScenePath = "Assets/_Project/Scenes/Title.unity";
        private const string SettingsPrefabPath = "Assets/_Project/Prefabs/SettingsMenu.prefab";

        private static IEnumerable<TestCaseData> TextPairs()
        {
            var pairs = new[]
            {
                (UiColorRole.Text, UiColorRole.Background),
                (UiColorRole.Text, UiColorRole.Panel),
                (UiColorRole.SubText, UiColorRole.Background),
                (UiColorRole.SubText, UiColorRole.Panel),
                (UiColorRole.OnAccent, UiColorRole.Accent)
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
        public void TitleTextsFollowTheTheme()
        {
            var scene = EditorSceneManager.OpenPreviewScene(TitleScenePath);
            try
            {
                GameObject canvas = scene.GetRootGameObjects().Single(root => root.name == "UI Canvas");
                AssertTextsFollowTheTheme(canvas.transform);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void SettingsTextsFollowTheTheme()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SettingsPrefabPath);
            AssertTextsFollowTheTheme(prefab.transform.Find("Settings Panel"));
        }

        private static void AssertTextsFollowTheTheme(Transform root)
        {
            TMP_Text[] labels = root.GetComponentsInChildren<TMP_Text>(true);
            Assert.That(labels, Is.Not.Empty);
            foreach (TMP_Text label in labels)
            {
                Assert.That(label.GetComponent<ThemedColor>(), Is.Not.Null, $"{label.name} の色が設定につながっていない");
                Assert.That(label.GetComponent<ThemedTextSize>(), Is.Not.Null, $"{label.name} の大きさが設定につながっていない");
            }
        }
    }
}
