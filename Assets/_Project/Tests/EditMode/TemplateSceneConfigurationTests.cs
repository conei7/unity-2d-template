using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>Build Settings に入れたシーンと、プレハブのつなぎ忘れを見つける。</summary>
    public sealed class TemplateSceneConfigurationTests
    {
        private static string[] ScenePaths =>
            EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

        [Test]
        public void TitleIsTheFirstScene()
        {
            Assert.That(ScenePaths, Is.Not.Empty, "Build Settings にシーンが無い");
            Assert.That(Path.GetFileNameWithoutExtension(ScenePaths[0]), Is.EqualTo("Title"), "起動すると先頭のシーンが開く");
        }

        [TestCaseSource(nameof(ScenePaths))]
        public void SceneHasNoMissingScripts(string path)
        {
            InScene(path, roots => AssertNoMissingScripts(path, roots));
        }

        [Test]
        public void PrefabsHaveNoMissingScripts()
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" });
            Assert.That(guids, Is.Not.Empty);
            foreach (string path in guids.Select(AssetDatabase.GUIDToAssetPath))
            {
                AssertNoMissingScripts(path, new[] { AssetDatabase.LoadAssetAtPath<GameObject>(path) });
            }
        }

        [TestCaseSource(nameof(ScenePaths))]
        public void SceneButtonsAreConnected(string path)
        {
            string[] sceneNames = ScenePaths.Select(Path.GetFileNameWithoutExtension).ToArray();
            InScene(path, roots =>
            {
                foreach (Button button in roots.SelectMany(root => root.GetComponentsInChildren<Button>(true)))
                {
                    AssertConnected($"{path} の {PathOf(button.transform)}", button, sceneNames);
                }
            });
        }

        // 空のままだと、その場面まで遊んで初めてエラーになる。空でよい欄は Tooltip に「空」と書いておく。
        [TestCaseSource(nameof(ScenePaths))]
        public void SceneFieldsAreFilled(string path)
        {
            InScene(path, roots =>
            {
                foreach (MonoBehaviour script in roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)))
                {
                    if (script != null && IsOurs(script))
                    {
                        AssertFilled($"{path} の {PathOf(script.transform)} の {script.GetType().Name}", script);
                    }
                }
            });
        }

        private static bool IsOurs(MonoBehaviour script)
        {
            return AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(script)).StartsWith("Assets/_Project/");
        }

        private static void AssertFilled(string place, MonoBehaviour script)
        {
            const BindingFlags Declared =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            var data = new SerializedObject(script);
            for (Type type = script.GetType(); type != typeof(MonoBehaviour); type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(Declared))
                {
                    SerializedProperty property = data.FindProperty(field.Name);
                    string tooltip = field.GetCustomAttribute<TooltipAttribute>()?.tooltip ?? string.Empty;
                    Assert.That(property == null || tooltip.Contains("空") || !IsEmpty(property), Is.True,
                        $"{place} の {field.Name} が空。空でよいなら、コードの Tooltip に「空でもよい」と書く");
                }
            }
        }

        private static bool IsEmpty(SerializedProperty property)
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference)
            {
                return property.objectReferenceValue == null;
            }

            return property.isArray && property.propertyType != SerializedPropertyType.String
                && Enumerable.Range(0, property.arraySize).Any(i => IsEmpty(property.GetArrayElementAtIndex(i)));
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
                if (target is SceneLoader)
                {
                    string destination = call.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue;
                    Assert.That(sceneNames, Does.Contain(destination), $"{place} の行き先が Build Settings に無い");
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

        private static void InScene(string path, Action<GameObject[]> check)
        {
            Scene scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                check(scene.GetRootGameObjects());
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static string PathOf(Transform item)
        {
            return item.parent == null ? item.name : $"{PathOf(item.parent)}/{item.name}";
        }
    }
}
