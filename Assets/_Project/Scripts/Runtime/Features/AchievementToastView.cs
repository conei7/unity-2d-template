using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 実績を解除したときの通知。続けて解除したら順に出す。
    /// 見せ終わる前にシーンが替わったら、次のシーンで出し直す。
    /// 遊んでいる所を隠さないように、ゲームのシーンではためておき、次のシーンで出す。
    /// </summary>
    // ゲームのスクリプトが Start で実績を解除しても出せるように、先に動く。
    [DefaultExecutionOrder(-50)]
    public sealed class AchievementToastView : MonoBehaviour
    {
        // まだ見せ終わっていない実績の ID。シーンが替わっても残るように、全シーンで同じ物を使う。
        private static readonly Queue<string> Waiting = new Queue<string>();

        [SerializeField] private AchievementCatalog catalog;
        [SerializeField] private UiPanelFade toast;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Image iconImage;
        [SerializeField, Tooltip("絵を決めていない実績に出す印")] private GameObject checkMark;
        [SerializeField, Min(0.1f)] private float visibleSeconds = 3f;
        [SerializeField, Tooltip("オフなら、このシーンでは出さずにためておき、次のシーンで出す")] private bool showsHere = true;

        /// <summary>このシーンで出すか。ゲームのシーンの中で結果を見せるときは、その間だけ true にする。</summary>
        public bool ShowsHere
        {
            get => showsHere;
            set => showsHere = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ClearWaiting()
        {
            Waiting.Clear();
        }

        private void OnEnable()
        {
            toast.HideNow();
            StartCoroutine(ShowInTurn());
        }

        private void Start()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.AchievementUnlocked += Show;
                GameProfile.Instance.Cleared += ClearWaiting;
            }
        }

        private void OnDestroy()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.AchievementUnlocked -= Show;
                GameProfile.Instance.Cleared -= ClearWaiting;
            }
        }

        /// <summary>実績の通知を出す。解除したときは自動で呼ばれる。</summary>
        public void Show(string id)
        {
            if (catalog.Find(id) == null)
            {
                Debug.LogWarning($"実績 {id} が {catalog.name} に無いので、通知も一覧も出ない", catalog);
                return;
            }

            Waiting.Enqueue(id);
        }

        private IEnumerator ShowInTurn()
        {
            while (true)
            {
                if (!showsHere || Waiting.Count == 0)
                {
                    yield return null;
                    continue;
                }

                AchievementDefinition definition = catalog.Find(Waiting.Peek());
                titleText.text = definition.title;
                iconImage.sprite = definition.icon;
                iconImage.enabled = definition.icon != null;
                checkMark.SetActive(definition.icon == null);
                toast.Open();
                yield return new WaitForSecondsRealtime(visibleSeconds);

                Waiting.TryDequeue(out _);
                toast.Close();
                while (toast.gameObject.activeSelf)
                {
                    yield return null;
                }
            }
        }
    }
}
