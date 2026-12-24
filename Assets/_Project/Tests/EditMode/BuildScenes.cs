using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>Build Settings に入れたシーンを順に調べるための助け。開いているシーンには触らない。</summary>
    internal static class BuildScenes
    {
        public static string[] Paths =>
            EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

        /// <summary>シーンを裏で開き、一番上の物を渡す。調べ終わったら閉じる。</summary>
        public static void Open(string path, Action<GameObject[]> check)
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
    }
}
