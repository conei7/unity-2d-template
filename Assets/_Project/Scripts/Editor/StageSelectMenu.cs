using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// ステージを選ぶ画面を使い始める。Scene List でチェックを付け、タイトルの「はじめる」の行き先を替える。
    /// </summary>
    public static class StageSelectMenu
    {
        private const string SelectPath = "Assets/_Project/Scenes/StageSelect.unity";
        private const string TitlePath = "Assets/_Project/Scenes/Title.unity";
        private const string StartButton = "Start Button";

        [MenuItem("Tools/Unity 2D Template/ステージを選ぶ画面を使う", false, 40)]
        public static void Use()
        {
            if (!System.IO.File.Exists(SelectPath))
            {
                Debug.LogError($"{SelectPath} が無い。");
                return;
            }

            if (EditorApplication.isPlaying || Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogError("Play を止めてシーンを保存してから、もう一度選ぶ。");
                return;
            }

            if (!ChangeStartButton())
            {
                Debug.LogError($"Title の {StartButton} に LoadScene が見つからない。On Click の行き先を自分で StageSelect に替える。");
                return;
            }

            var scenes = EditorBuildSettings.scenes.Where(scene => scene.path != SelectPath).ToList();
            scenes.Insert(Mathf.Min(1, scenes.Count), new EditorBuildSettingsScene(SelectPath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("ステージを選ぶ画面を使うようにした。ステージは StageCatalog に並べる。");
        }

        private static bool ChangeStartButton()
        {
            Scene title = SceneManager.GetSceneByPath(TitlePath);
            bool wasOpen = title.isLoaded;
            if (!wasOpen)
            {
                title = EditorSceneManager.OpenScene(TitlePath, OpenSceneMode.Additive);
            }

            try
            {
                Button button = title.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Button>(true))
                    .FirstOrDefault(item => item.name == StartButton);
                if (button == null)
                {
                    return false;
                }

                var data = new SerializedObject(button);
                SerializedProperty calls = data.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
                for (int i = 0; i < calls.arraySize; i++)
                {
                    SerializedProperty call = calls.GetArrayElementAtIndex(i);
                    if (call.FindPropertyRelative("m_MethodName").stringValue == nameof(SceneLoader.LoadScene))
                    {
                        call.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue = "StageSelect";
                        data.ApplyModifiedProperties();
                        return EditorSceneManager.SaveScene(title);
                    }
                }

                return false;
            }
            finally
            {
                if (!wasOpen)
                {
                    EditorSceneManager.CloseScene(title, true);
                }
            }
        }
    }
}
