using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate
{
    /// <summary>
    /// ゲームの時間を止めたり遅くしたりする窓口。Time.timeScale はここだけが書き換える。
    /// ポーズとヒットストップが重なっても、片方がもう片方を打ち消さない。シーンが替わると元に戻る。
    /// </summary>
    public static class GameTime
    {
        private const float LongestStep = 0.05f;

        private static bool pausedByGame;
        private static int openMenus;
        private static int resumedFrame = -1;
        private static float speed = 1f;
        private static float hitStopEndsAt;
        private static Clock clock;

        /// <summary>
        /// ポーズ中か。ゲームの操作は、これが false のときだけ読む。
        /// 閉じたフレームも true なので、「つづける」を押したボタンでゲームが動かない。
        /// </summary>
        public static bool IsPaused => IsStopped || Time.frameCount == resumedFrame;

        /// <summary>ゲームの速さ。1 がふつうで、0.5 なら半分になる。ポーズを閉じるとこの速さへ戻る。</summary>
        public static float Speed
        {
            get => speed;
            set
            {
                speed = Mathf.Max(0f, value);
                Apply();
            }
        }

        /// <summary>
        /// ポーズ中も進む、1フレームの秒数。画面のフェードなどに使う。
        /// 読み込みで画面が固まった分は数えないので、フェードが飛ばない。
        /// </summary>
        public static float RealDeltaTime => Mathf.Min(Time.unscaledDeltaTime, LongestStep);

        private static bool IsStopped => pausedByGame || openMenus > 0;

        /// <summary>
        /// 強化を選ぶ画面などで、ゲームを止める、または動かす。
        /// 設定と確認の画面は自分で止めるので、呼ばなくてよい。それを閉じても、ここで止めた分は止まったままになる。
        /// </summary>
        public static void SetPaused(bool value)
        {
            bool wasStopped = IsStopped;
            pausedByGame = value;
            HandlePauseChanged(wasStopped);
        }

        /// <summary>開いたときに true、閉じたときに false で1回ずつ呼ぶ。重ねて開いた画面を全部閉じると動き出す。</summary>
        internal static void SetPausedByMenu(bool value)
        {
            bool wasStopped = IsStopped;
            openMenus = Mathf.Max(0, openMenus + (value ? 1 : -1));
            HandlePauseChanged(wasStopped);
        }

        /// <summary>
        /// ヒットストップ。当たった手ごたえを出すために、決めた秒数だけゲームを止める。
        /// 軽い当たりなら 0.05 秒、重い当たりなら 0.15 秒くらい。
        /// </summary>
        public static void HitStop(float seconds)
        {
            if (seconds <= 0f)
            {
                return;
            }

            if (clock == null)
            {
                clock = new GameObject(nameof(GameTime)).AddComponent<Clock>();
                Object.DontDestroyOnLoad(clock.gameObject);
            }

            hitStopEndsAt = Mathf.Max(hitStopEndsAt, Time.unscaledTime + seconds);
            Apply();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            clock = null;
            ResetTime();
            SceneManager.sceneUnloaded -= HandleSceneUnloaded;
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
        }

        // シーンが入れ替わるとき、次のシーンの Awake より前に呼ばれる。
        // 止めたまま移っても、次のシーンはふつうの速さで始まる。重ねて開いたシーンを閉じただけなら何もしない。
        private static void HandleSceneUnloaded(Scene scene)
        {
            if (!SceneManager.GetActiveScene().isLoaded)
            {
                ResetTime();
            }
        }

        private static void ResetTime()
        {
            pausedByGame = false;
            openMenus = 0;
            resumedFrame = -1;
            speed = 1f;
            hitStopEndsAt = 0f;
            Apply();
        }

        private static void HandlePauseChanged(bool wasStopped)
        {
            if (wasStopped && !IsStopped)
            {
                resumedFrame = Time.frameCount;
            }

            Apply();
        }

        private static void Apply()
        {
            Time.timeScale = IsStopped || hitStopEndsAt > 0f ? 0f : speed;
        }

        // ゲームが止まっている間も動く時計。最初のヒットストップのときに1つだけ作る。
        private sealed class Clock : MonoBehaviour
        {
            private void Update()
            {
                if (hitStopEndsAt > 0f && Time.unscaledTime >= hitStopEndsAt)
                {
                    hitStopEndsAt = 0f;
                    Apply();
                }
            }
        }
    }
}
