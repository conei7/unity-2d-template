using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>Scene List に入れたシーンと、プレハブとデータのつなぎ忘れを見つける。</summary>
    public sealed class TemplateSceneConfigurationTests
    {
        private static string[] ScenePaths => BuildScenes.Paths;

        [Test]
        public void TitleIsTheFirstScene()
        {
            Assert.That(ScenePaths, Is.Not.Empty, "Build Profiles の Scene List にシーンが無い");
            Assert.That(Path.GetFileNameWithoutExtension(ScenePaths[0]), Is.EqualTo("Title"), "起動すると先頭のシーンが開く");
        }

        [TestCaseSource(nameof(ScenePaths))]
        public void SceneHasNoMissingScripts(string path)
        {
            BuildScenes.Open(path, roots => AssertNoMissingScripts(path, roots));
        }

        [Test]
        public void PrefabsHaveNoMissingScripts()
        {
            string[] paths = PathsOf("t:Prefab");
            Assert.That(paths, Is.Not.Empty);
            foreach (string path in paths)
            {
                AssertNoMissingScripts(path, new[] { AssetDatabase.LoadAssetAtPath<GameObject>(path) });
            }
        }

        // Extras のように中身の高さに合わせて並べる画面では、Layout Element の高さが使われる。
        [Test]
        public void ButtonsAndRowsHaveOneHeight()
        {
            foreach (string path in PathsOf("t:Prefab").Where(path => path.StartsWith("Assets/_Project/Prefabs/UI/")))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab.TryGetComponent(out LayoutElement layout) && layout.preferredHeight >= 0f)
                {
                    float height = ((RectTransform)prefab.transform).sizeDelta.y;
                    Assert.That(new[] { layout.minHeight, layout.preferredHeight }, Is.All.EqualTo(height),
                        $"{path} の高さと、Layout Element の Min Height と Preferred Height を同じ値にする");
                }
            }
        }

        [TestCaseSource(nameof(ScenePaths))]
        public void SceneButtonsAreConnected(string path)
        {
            string[] sceneNames = ScenePaths.Select(Path.GetFileNameWithoutExtension).ToArray();
            BuildScenes.Open(path, roots =>
            {
                foreach (Button button in roots.SelectMany(root => root.GetComponentsInChildren<Button>(true)))
                {
                    AssertConnected($"{path} の {PathOf(button.transform)}", button, sceneNames);
                }
            });
        }

        // 空のままだと、その場面まで遊んで初めてエラーになる。空でよい欄は Tooltip に「空でもよい」と書いておく。
        [TestCaseSource(nameof(ScenePaths))]
        public void SceneFieldsAreFilled(string path)
        {
            BuildScenes.Open(path, roots =>
            {
                foreach (MonoBehaviour script in roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)))
                {
                    AssertFilled($"{path} の {PathOf(script.transform)}", script);
                }
            });
        }

        // シーンやほかのプレハブの中に置くものと、バリアントの元にするものは、使う側で埋める欄がある。
        // それは使う側を調べるときに一緒に見る。使う側だけで埋めた欄は、元が空でも見つからない。
        [Test]
        public void SpawnedPrefabFieldsAreFilled()
        {
            string[] paths = PathsOf("t:Prefab");
            var used = new HashSet<string>();
            foreach (string path in paths)
            {
                used.UnionWith(PrefabsUsedIn(new[] { AssetDatabase.LoadAssetAtPath<GameObject>(path) }));
            }

            foreach (string path in ScenePaths)
            {
                BuildScenes.Open(path, roots => used.UnionWith(PrefabsUsedIn(roots)));
            }

            foreach (string path in paths.Where(path => !used.Contains(path)))
            {
                foreach (MonoBehaviour script in AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MonoBehaviour>(true))
                {
                    AssertFilled($"{path} の {PathOf(script.transform)}", script);
                }
            }
        }

        [Test]
        public void DataFieldsAreFilled()
        {
            foreach (string path in PathsOf("t:ScriptableObject"))
            {
                AssertFilled(path, AssetDatabase.LoadAssetAtPath<ScriptableObject>(path));
            }
        }

        // つないでいない音は、設定の音量を 0 にしても鳴る。
        [Test]
        public void EverySoundFollowsTheVolumeSetting()
        {
            var places = new List<(string path, AudioSource source)>();
            foreach (string path in PathsOf("t:Prefab"))
            {
                places.AddRange(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<AudioSource>(true)
                    .Select(source => (path, source)));
            }

            AssertSoundsAreConnected(places);
            foreach (string path in ScenePaths)
            {
                BuildScenes.Open(path, roots => AssertSoundsAreConnected(roots
                    .SelectMany(root => root.GetComponentsInChildren<AudioSource>(true)).Select(source => (path, source))));
            }
        }

        private static void AssertSoundsAreConnected(IEnumerable<(string path, AudioSource source)> places)
        {
            foreach ((string path, AudioSource source) in places)
            {
                Assert.That(source.outputAudioMixerGroup, Is.Not.Null,
                    $"{path} の {PathOf(source.transform)} の Output が空。曲は BGM、効果音は SE を入れる");
            }
        }

        private static IEnumerable<string> PrefabsUsedIn(IEnumerable<GameObject> roots)
        {
            return roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(item => PrefabUtility.GetCorrespondingObjectFromSource(item.gameObject))
                .Where(source => source != null).Select(AssetDatabase.GetAssetPath);
        }

        private static string[] PathsOf(string filter)
        {
            return AssetDatabase.FindAssets(filter, new[] { "Assets/_Project" })
                .Select(AssetDatabase.GUIDToAssetPath).Distinct().ToArray();
        }

        private static void AssertFilled(string place, UnityEngine.Object target)
        {
            // 買った素材や Unity のスクリプトは調べない。
            MonoScript script = target is MonoBehaviour behaviour ? MonoScript.FromMonoBehaviour(behaviour)
                : target is ScriptableObject asset ? MonoScript.FromScriptableObject(asset)
                : null;
            if (AssetDatabase.GetAssetPath(script).StartsWith("Assets/_Project/"))
            {
                var data = new SerializedObject(target);
                AssertFilled($"{place} の {target.GetType().Name}", target.GetType(), data.FindProperty);
            }
        }

        // Unity の部品を継いだスクリプトでは、Unity が決めた欄の空は直しようがない。自分で書いた欄だけを調べる。
        // Scripts/Runtime の外に置いたスクリプトは Assembly-CSharp に入り、asmdef が無い。
        private static bool IsOurs(Type type)
        {
            string assembly = type.Assembly.GetName().Name;
            string path = CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(assembly);
            return path != null ? path.StartsWith("Assets/_Project/") : assembly == "Assembly-CSharp";
        }

        private static void AssertFilled(string place, Type type, Func<string, SerializedProperty> find)
        {
            const BindingFlags Declared =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            for (; type != null && IsOurs(type); type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(Declared))
                {
                    SerializedProperty property = find(field.Name);
                    string tooltip = field.GetCustomAttribute<TooltipAttribute>()?.tooltip ?? string.Empty;
                    if (property != null && !Regex.IsMatch(tooltip, "空(なら|でも?よい|にしてよい)"))
                    {
                        AssertFilled($"{place} の {field.Name}", field.FieldType, property);
                    }
                }
            }
        }

        private static void AssertFilled(string place, Type type, SerializedProperty property)
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference)
            {
                Assert.That(property.objectReferenceValue, Is.Not.Null,
                    $"{place} が空。空でよいなら、コードの Tooltip に「空でもよい」と書く");
            }
            else if (property.isArray && property.propertyType != SerializedPropertyType.String)
            {
                Type itemType = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
                for (int i = 0; i < property.arraySize; i++)
                {
                    AssertFilled($"{place} の {i} 番目", itemType, property.GetArrayElementAtIndex(i));
                }
            }
            else if (property.propertyType == SerializedPropertyType.Generic)
            {
                AssertFilled(place, type, property.FindPropertyRelative);
            }
        }

        // コードでつなぐボタンもあるので、何もつないでいないだけなら通す。
        private static void AssertConnected(string place, Button button, string[] sceneNames)
        {
            SerializedProperty calls = new SerializedObject(button).FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            for (int i = 0; i < calls.arraySize; i++)
            {
                SerializedProperty call = calls.GetArrayElementAtIndex(i);
                UnityEngine.Object target = call.FindPropertyRelative("m_Target").objectReferenceValue;
                string method = call.FindPropertyRelative("m_MethodName").stringValue;
                Assert.That(target, Is.Not.Null, $"{place} の押したときの相手が無い");
                Assert.That(target.GetType().GetMethods().Select(item => item.Name), Does.Contain(method),
                    $"{place} が呼ぶ {method} が {target.GetType().Name} に無い");
                if (method == nameof(SceneLoader.LoadScene) || method == nameof(SceneLoader.LoadPreviousScene)
                    || method == nameof(SettingsMenuController.LeaveTo))
                {
                    string destination = call.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue;
                    Assert.That(sceneNames, Does.Contain(destination), $"{place} の行き先が Build Profiles の Scene List に無い");
                }
            }
        }

        private static void AssertNoMissingScripts(string place, IEnumerable<GameObject> roots)
        {
            foreach (Transform item in roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)))
            {
                Assert.That(
                    GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject),
                    Is.Zero,
                    $"{place} の {PathOf(item)} に、中身の無いスクリプトが付いている");
            }
        }

        private static string PathOf(Transform item)
        {
            return item.parent == null ? item.name : $"{PathOf(item.parent)}/{item.name}";
        }
    }
}
