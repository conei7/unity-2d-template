using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 操作を教える1行。文は、使っている道具に合わせて替わる。
    /// プレイヤーがその操作をしたら <see cref="Done"/> を呼ぶ。消えて、次に遊ぶときも出ない。
    /// 2つ目からは Show On Start をオフにして、教えたいときに <see cref="Show"/> を呼ぶ。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OneTimeHint : MonoBehaviour
    {
        [SerializeField, Tooltip("覚えたことを残す名前。ヒントごとに変える")] private string id = "move";
        [SerializeField, Tooltip("シーンが開いたらすぐ出す")] private bool showOnStart = true;
        [SerializeField, Tooltip("キーボードとマウスのときの文。20字以内")] private string keyboardText;
        [SerializeField, Tooltip("空ならキーボードの文を出す")] private string gamepadText;
        [SerializeField, Tooltip("空ならキーボードの文を出す")] private string touchText;
        [SerializeField] private UiPanelFade panel;
        [SerializeField] private TMP_Text label;

        private bool isDone;

        // 統計の一覧には無い ID なので、統計の画面には出ない。
        private string StatisticId => "hint_" + id;

        private void Awake()
        {
            isDone = GameProfile.Instance != null && GameProfile.Instance.GetStatistic(StatisticId) > 0d;
            panel.HideNow();
        }

        private void Start()
        {
            if (showOnStart)
            {
                Show();
            }
        }

        private void Update()
        {
            string text = UiInput.Device == UiInputDevice.Gamepad ? gamepadText
                : UiInput.Device == UiInputDevice.Touch ? touchText
                : keyboardText;
            label.text = string.IsNullOrEmpty(text) ? keyboardText : text;
        }

        /// <summary>ヒントを出す。もう覚えた操作なら出さない。</summary>
        public void Show()
        {
            if (!isDone)
            {
                panel.Open();
            }
        }

        /// <summary>プレイヤーがその操作をしたときに呼ぶ。何度呼んでもよい。</summary>
        public void Done()
        {
            if (isDone)
            {
                return;
            }

            isDone = true;
            GameProfile.Instance?.SetStatistic(StatisticId, 1d);
            panel.Close();
        }
    }
}
