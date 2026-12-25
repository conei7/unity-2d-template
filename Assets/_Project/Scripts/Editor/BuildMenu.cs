using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate.Editor
{
    /// <summary>
    /// ゲームを Builds/ へ書き出す。入るのは Build Profiles の Scene List でチェックを付けたシーン。
    /// Unity を閉じたままコマンドから呼ぶと、書き出せたら0、だめなら1で終わる。
    /// </summary>
    public static class BuildMenu
    {
        [MenuItem("Tools/Unity 2D Template/Web版を書き出す", false, 60)]
        public static void BuildWeb() => Build(BuildTarget.WebGL, "Builds/WebGL");

        [MenuItem("Tools/Unity 2D Template/Windows版を書き出す", false, 61)]
        public static void BuildWindows()
        {
            string title = string.Join("_", PlayerSettings.productName.Split(Path.GetInvalidFileNameChars()));
            Build(BuildTarget.StandaloneWindows64, $"Builds/Windows/{title}", $"{title}.exe");
        }

        private static void Build(BuildTarget target, string folder, string fileName = "")
        {
            bool succeeded = TryBuild(target, folder, fileName);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(succeeded ? 0 : 1);
            }
        }

        private static bool TryBuild(BuildTarget target, string folder, string fileName)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target))
            {
                Debug.LogError($"書き出せない。Unity Hub で、この版の Unity に {target} の Build Support を足す。");
                return false;
            }

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isDirty)
                {
                    Debug.LogError($"書き出せない。{SceneManager.GetSceneAt(i).name} シーンを保存してから、もう一度書き出す。");
                    return false;
                }
            }

            string path = Path.Combine(folder, fileName);
            BuildSummary summary = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, path, target, BuildOptions.None).summary;
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"書き出せなかった（{summary.result}）。上に出ているエラーを直す。");
                return false;
            }

            MoveBackupsOut(folder);
            Debug.Log($"書き出した: {folder}（{summary.totalSize / 1048576f:0.0} MB、{summary.totalTime.TotalMinutes:0} 分）");
            return true;
        }

        // Unity はゲームの隣に、配らない控えのフォルダも作る。中にこの PC のフォルダの名前が書いてあるので、配るフォルダの外へ移す。
        private static void MoveBackupsOut(string folder)
        {
            foreach (string backup in Directory.GetDirectories(folder))
            {
                string name = Path.GetFileName(backup);
                if (name.Contains("DontShip") || name.Contains("DoNotShip"))
                {
                    string destination = Path.Combine(Path.GetDirectoryName(folder), name);
                    if (Directory.Exists(destination))
                    {
                        Directory.Delete(destination, true);
                    }

                    Directory.Move(backup, destination);
                }
            }
        }
    }
}
