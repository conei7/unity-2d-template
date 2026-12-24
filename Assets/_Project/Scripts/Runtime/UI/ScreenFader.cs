using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate
{
    /// <summary>
    /// シーンを替えるときのフェード。最初のシーンに置いた1つがそのまま残って全シーンで働く。
    /// ポーズ中も動く。
    /// </summary>
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFader : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.15f;
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.15f;

        private static ScreenFader instance;

        private CanvasGroup group;
        private bool leaving;
        private Coroutine routine;

        /// <summary>今のシーンを離れる途中か。この間は次の移動も設定も受け付けない。</summary>
        public static bool IsLeaving => instance != null && instance.leaving;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                SceneManager.sceneUnloaded -= HandleSceneUnloaded;
                instance = null;
            }
        }

        /// <summary>暗くしてからシーンを読み込む。シーンにフェードが無ければすぐ読み込む。</summary>
        public static void LoadScene(string sceneName)
        {
            if (instance == null || !instance.isActiveAndEnabled)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }

            if (instance.leaving)
            {
                return;
            }

            // 前のシーンから明けている途中でも、すぐ次へ移れる。
            if (instance.routine != null)
            {
                instance.StopCoroutine(instance.routine);
            }

            instance.routine = instance.StartCoroutine(instance.FadeAndLoad(sceneName));
        }

        // シーンが入れ替わるとき、次のシーンの Awake より前に呼ばれる。
        // 開いたとたんに別のシーンへ移るときも受け付ける。
        private void HandleSceneUnloaded(Scene scene)
        {
            if (!SceneManager.GetActiveScene().isLoaded)
            {
                leaving = false;
            }
        }

        private IEnumerator FadeAndLoad(string sceneName)
        {
            leaving = true;
            group.blocksRaycasts = true;
            EventSystem events = EventSystem.current;
            if (events != null)
            {
                events.sendNavigationEvents = false;
            }

            yield return Fade(1f, fadeOutSeconds);

            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
            while (load != null && !load.isDone)
            {
                yield return null;
            }

            // 読み込めなかったときは元のシーンが残るので、操作を戻す。
            if (events != null)
            {
                events.sendNavigationEvents = true;
            }

            leaving = false;
            group.blocksRaycasts = false;
            yield return Fade(0f, fadeInSeconds);
            routine = null;
        }

        private IEnumerator Fade(float goal, float seconds)
        {
            while (!Mathf.Approximately(group.alpha, goal))
            {
                float step = seconds > 0f ? GameTime.RealDeltaTime / seconds : 1f;
                group.alpha = Mathf.MoveTowards(group.alpha, goal, step);
                yield return null;
            }
        }
    }
}
