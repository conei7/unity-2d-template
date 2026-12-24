using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 「+100」のような文字を、ゲームの世界のその場所に出す。ぽんと現れ、上へ動いて消える。
    /// 同じ所へ続けて出すと、前の文字が上へよける。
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
        [SerializeField, Min(0f), Tooltip("同じ所へ続けて出したとき、前の文字が上へよける長さ")] private float spacing = 0.7f;

        private readonly List<Item> items = new List<Item>();
        private readonly Stack<TMP_Text> unused = new Stack<TMP_Text>();

        /// <summary>強調の色で出す。</summary>
        public void Show(string text, Vector3 position)
        {
            Show(text, position, UiThemeSettings.Current.GetColor(UiColorRole.Accent));
        }

        public void Show(string text, Vector3 position, Color color)
        {
            foreach (Item other in items)
            {
                Vector3 distance = other.Start - position;
                if (Mathf.Abs(distance.x) < spacing * 2f && Mathf.Abs(distance.y) < spacing)
                {
                    other.LiftGoal += spacing;
                }
            }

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
                item.Lift = Mathf.MoveTowards(
                    item.Lift, item.LiftGoal, spacing / AppearSeconds * GameTime.RealDeltaTime);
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
            label.position = item.Start
                + Vector3.up * (rise * Ease.OutCubic(item.Time / seconds) + item.Lift);
            label.localScale = Vector3.one * Ease.OutBack(item.Time / AppearSeconds);
            item.Label.alpha = Mathf.Clamp01((seconds - item.Time) / FadeSeconds);
        }

        private sealed class Item
        {
            public TMP_Text Label;
            public Vector3 Start;
            public float Time;
            public float Lift;
            public float LiftGoal;
        }
    }
}
