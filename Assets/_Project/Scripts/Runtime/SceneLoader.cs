using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate
{
    /// <summary>名前を渡したシーンへ移る。ボタンの On Click からも呼べる。</summary>
    public sealed class SceneLoader : MonoBehaviour
    {
        private static string currentScene;
        private static string previousScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            currentScene = null;
            previousScene = null;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
            {
                previousScene = currentScene;
                currentScene = scene.name;
            }
        }

        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("移る先のシーンの名前が空なので、移らない", this);
                return;
            }

            ScreenFader.LoadScene(sceneName);
        }

        /// <summary>
        /// 1つ前にいたシーンへ戻る。結果の画面の「もう一回」で使うと、遊んでいたステージがまた始まる。
        /// このシーンを直接 Play したときのように前のシーンが無ければ、fallback へ移る。
        /// </summary>
        public void LoadPreviousScene(string fallback)
        {
            bool hasPrevious = !string.IsNullOrEmpty(previousScene) && previousScene != currentScene;
            LoadScene(hasPrevious ? previousScene : fallback);
        }
    }
}
