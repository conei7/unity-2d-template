using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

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
                (UiColorRole.Danger, UiColorRole.Background),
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
        public void HeadingFontFollowsTheTheme()
        {
            UiTheme before = UiThemeSettings.Current;
            var label = new GameObject("Label", typeof(TextMeshProUGUI), typeof(ThemedFont));
            try
            {
                foreach (string guid in AssetDatabase.FindAssets("t:UiTheme"))
                {
                    var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(AssetDatabase.GUIDToAssetPath(guid));
                    if (theme.HeadingFont == null)
                    {
                        continue;
                    }

                    UiThemeSettings.Instance.Use(theme);
                    Assert.That(label.GetComponent<TMP_Text>().font, Is.EqualTo(theme.HeadingFont), theme.name);
                    Assert.That(theme.HeadingMaterial.mainTexture, Is.EqualTo(theme.HeadingFont.atlasTexture),
                        $"{theme.name} のマテリアルが、別のフォントのもの");
                }
            }
            finally
            {
                UiThemeSettings.Instance.Use(before);
                Object.DestroyImmediate(label);
            }
        }

        [Test]
        public void ThingsInTheGameCanFollowTheThemeToo()
        {
            var sprite = new GameObject("Sprite", typeof(SpriteRenderer), typeof(ThemedColor));
            var tilemap = new GameObject("Tilemap", typeof(Tilemap), typeof(ThemedColor));
            var particles = new GameObject("Particles", typeof(ParticleSystem), typeof(ThemedColor));
            Color[] painted =
            {
                sprite.GetComponent<SpriteRenderer>().color,
                tilemap.GetComponent<Tilemap>().color,
                particles.GetComponent<ParticleSystem>().main.startColor.color
            };
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(tilemap);
            Object.DestroyImmediate(particles);
            Assert.That(painted, Is.All.EqualTo(UiThemeSettings.Current.GetColor(UiColorRole.Text)));
        }

        [Test]
        public void SceneTextsFollowTheTheme()
        {
            foreach (string path in BuildScenes.Paths)
            {
                BuildScenes.Open(path, roots => AssertTextsFollowTheTheme(
                    path, roots.SelectMany(root => root.GetComponentsInChildren<TextMeshProUGUI>(true))));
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
                AssertReadableWhenSelected(place, label);
            }
        }

        // ボタンや札は、選ぶと面の色が変わる。足した文字の色も一緒に変えないと読めなくなる。
        // 後ろが写真や自分で塗った絵のときは、色が分からないので調べない。
        private static void AssertReadableWhenSelected(string place, TextMeshProUGUI label)
        {
            var feel = label.GetComponentInParent<UiSelectableFeel>(true);
            var color = label.GetComponent<ThemedColor>();
            Image back = feel != null && color.enabled ? ImageBehind(label.transform, feel.transform) : null;
            if (back != null && back.TryGetComponent(out ThemedColor surface) && surface.enabled
                && RoleWhenSelected(surface, out bool changes) != UiColorRole.None)
            {
                UiTheme theme = UiThemeSettings.Current;
                float ratio = UiTheme.ContrastRatio(
                    theme.GetColor(RoleWhenSelected(color, out _)), theme.GetColor(RoleWhenSelected(surface, out _)));
                Assert.That(ratio, Is.GreaterThanOrEqualTo(ReadableRatio),
                    $"{place} の {feel.name} の {label.name} は、選ぶと後ろの {back.name} の上で読めない。" + (changes
                        ? "元からある Label を複製して作る"
                        : "ThemedColor の Changes When Selected をオフにして、後ろの色の上で読める色を選ぶ"));
            }
        }

        private static UiColorRole RoleWhenSelected(ThemedColor color, out bool changes)
        {
            var data = new SerializedObject(color);
            changes = data.FindProperty("changesWhenSelected").boolValue;
            return (UiColorRole)data.FindProperty(changes ? "selectedRole" : "role").intValue;
        }

        // 文字のすぐ後ろにある絵。隣に置いた小さな絵や、文字が外にはみ出した札は飛ばす。
        private static Image ImageBehind(Transform label, Transform button)
        {
            for (Transform item = label; item != button; item = item.parent)
            {
                Rect text = AreaInParent(item);
                // 並べるしくみが大きさを決める物は、幅か高さが 0 で保存されていることがある。
                Rect parent = ((RectTransform)item.parent).rect;
                bool isInside = parent.width <= 0f || parent.height <= 0f || parent.Contains(text.center);
                for (int i = item.GetSiblingIndex() - 1; i >= 0; i--)
                {
                    var beside = (RectTransform)item.parent.GetChild(i);
                    bool isFull = isInside && beside.anchorMin == Vector2.zero && beside.anchorMax == Vector2.one;
                    if (IsPainted(beside, out Image image) && (isFull || Covers(AreaInParent(beside), text)))
                    {
                        return image;
                    }
                }

                if (isInside && IsPainted(item.parent, out Image back))
                {
                    return back;
                }
            }

            return null;
        }

        // 押す所を広げただけの透明な絵や、薄く重ねた絵は、後ろの色が見えるので飛ばす。
        private static bool IsPainted(Transform item, out Image image)
        {
            if (!item.TryGetComponent(out image) || !item.gameObject.activeSelf || !image.enabled)
            {
                return false;
            }

            return 0.5f <= (item.TryGetComponent(out ThemedColor color) && color.enabled
                ? new SerializedObject(color).FindProperty("opacity").floatValue
                : image.color.a);
        }

        private static Rect AreaInParent(Transform item)
        {
            Rect area = ((RectTransform)item).rect;
            area.position += (Vector2)item.localPosition;
            return area;
        }

        private static bool Covers(Rect outer, Rect inner)
        {
            return outer.xMin <= inner.xMin && outer.xMax >= inner.xMax
                && outer.yMin <= inner.yMin && outer.yMax >= inner.yMax;
        }
    }
}
