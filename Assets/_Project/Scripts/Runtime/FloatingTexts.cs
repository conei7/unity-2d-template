using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 「+100」のような文字を、ゲームの世界のその場所に出す。ぽんと現れ、上へ動いて消える。
    /// 出し終えた文字は使い回す。ヒットストップ中も動き、ポーズ中は止まる。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FloatingTexts : MonoBehaviour
    {
        // 現れるのと消えるのにかける秒数。
        private const float AppearSeconds = 0.15f;
        private const float FadeSeconds = 0.2f;

        [SerializeField] private TMP_Text prefab;
        [SerializeField, Min(0.4f), Tooltip("現れてから消えるまでの秒数")] private float seconds = 0.7f;
        [SerializeField, Tooltip("消えるまでに上へ動く長さ")] private float rise = 1f;

        private readonly List<Item> items = new List<Item>();
        private readonly Stack<TMP_Text> unused = new Stack<TMP_Text>();

        /// <summary>強調の色で出す。</summary>
        public void Show(string text, Vector3 position)
        {
            Show(text, position, UiThemeSettings.Current.GetColor(UiColorRole.Accent));
        }

        public void Show(string text, Vector3 position, Color color)
        {
            TMP_Text label = unused.Count > 0 ? unused.Pop() : Instantiate(prefab, transform);
            label.gameObject.SetActive(true);
            label.text = text;
            label.color = color;
            var item = new Item { Label = label, Start = position };
            items.Add(item);
            Move(item);
        }

        private void Update()
        {
            if (GameTime.IsPaused)
            {
                return;
            }

            for (int i = items.Count - 1; i >= 0; i--)
            {
                Item item = items[i];
                item.Time += GameTime.RealDeltaTime;
                if (item.Time < seconds)
                {
                    Move(item);
                    continue;
                }

                item.Label.gameObject.SetActive(false);
                unused.Push(item.Label);
                items.RemoveAt(i);
            }
        }

        private void Move(Item item)
        {
            Transform label = item.Label.transform;
            label.position = item.Start + Vector3.up * (rise * Ease.OutCubic(item.Time / seconds));
            label.localScale = Vector3.one * Ease.OutBack(item.Time / AppearSeconds);
            item.Label.alpha = Mathf.Clamp01((seconds - item.Time) / FadeSeconds);
        }

        private sealed class Item
        {
            public TMP_Text Label;
            public Vector3 Start;
            public float Time;
        }
    }
}
