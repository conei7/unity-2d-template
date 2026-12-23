using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// ボタンや行の並びを、キーボードかゲームパッドだけで操作できるようにする。
    /// 開いたとき最初の項目を選び、端まで行くと反対の端へ回る。
    /// HorizontalLayoutGroup で横に並べた項目どうしは、左右キーで移る。
    /// 「戻る」を押すと、決めておいた項目を押したのと同じになる。
    /// 重ねて開いたときは最後に開いた並びだけが動き、閉じると前の並びの同じ項目へ戻る。
    /// </summary>
    // EventSystem のあと、ボタンの反応より前に動かす。選択が外れても同じフレームで戻る。
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class UiMenu : MonoBehaviour
    {
        [SerializeField, Tooltip("最初に選ぶ項目。空なら先頭")] private Selectable first;
        [SerializeField, Tooltip("「戻る」で押す項目。空なら何も起きない")] private Selectable back;

        private static readonly List<UiMenu> OpenMenus = new List<UiMenu>();

        private readonly List<Selectable> items = new List<Selectable>();
        private GameObject lastSelected;
        private Vector2? firstPointerPosition;

        /// <summary>この並びで今選んでいる項目。まだ無ければ null。</summary>
        public GameObject Current => lastSelected;

        /// <summary>重ねて開いた中で一番手前か。操作を受けるのは手前の並びだけ。</summary>
        public bool IsFront => OpenMenus.Count > 0 && OpenMenus[OpenMenus.Count - 1] == this;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOpenMenus()
        {
            OpenMenus.Clear();
        }

        private void OnEnable()
        {
            OpenMenus.Add(this);
            lastSelected = null;
            firstPointerPosition = null;
            Rebuild();
        }

        /// <summary>
        /// マウスが動いたと言えるか。開いた直後はマウスの位置が飛んで届くことがあるので、
        /// 1回目の位置を覚えて、そこから動いたときだけ選択を移す。
        /// </summary>
        public bool HasPointerMoved(Vector2 position)
        {
            if (firstPointerPosition == null)
            {
                firstPointerPosition = position;
                return false;
            }

            return (position - firstPointerPosition.Value).sqrMagnitude > 1f;
        }

        private void OnDisable()
        {
            OpenMenus.Remove(this);
        }

        private void Update()
        {
            EventSystem events = EventSystem.current;
            if (!IsFront || events == null)
            {
                return;
            }

            if (back != null && back.isActiveAndEnabled && back.IsInteractable()
                && !ScreenFader.IsLeaving && UiInput.TakeCancel())
            {
                ExecuteEvents.Execute(back.gameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
                return;
            }

            GameObject selected = events.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy && selected.transform.IsChildOf(transform))
            {
                lastSelected = selected;
                return;
            }

            GameObject next = lastSelected != null && lastSelected.activeInHierarchy ? lastSelected : FirstItem();
            if (next != null)
            {
                lastSelected = next;
                events.SetSelectedGameObject(next);
            }
        }

        /// <summary>項目を増減したり、押せるかどうかを変えたりしたあとに呼ぶ。</summary>
        public void Rebuild()
        {
            GetComponentsInChildren(false, items);
            items.RemoveAll(item => !item.enabled || !item.IsInteractable());

            List<List<Selectable>> rows = SplitIntoRows();
            for (int i = 0; i < rows.Count; i++)
            {
                List<Selectable> row = rows[i];
                List<Selectable> above = rows[(i + rows.Count - 1) % rows.Count];
                List<Selectable> below = rows[(i + 1) % rows.Count];
                for (int k = 0; k < row.Count; k++)
                {
                    // 横の並びへ上下から入るときは右端を選ぶ。右端には「とじる」のような押しても困らない項目を置く。
                    row[k].navigation = new Navigation
                    {
                        mode = Navigation.Mode.Explicit,
                        selectOnUp = rows.Count > 1 ? above[above.Count - 1] : null,
                        selectOnDown = rows.Count > 1 ? below[below.Count - 1] : null,
                        selectOnLeft = row.Count > 1 ? row[(k + row.Count - 1) % row.Count] : null,
                        selectOnRight = row.Count > 1 ? row[(k + 1) % row.Count] : null
                    };
                }
            }
        }

        // 横に並べた項目は1段にまとめる。ほかは1つで1段。
        private List<List<Selectable>> SplitIntoRows()
        {
            var rows = new List<List<Selectable>>();
            Transform lastGroup = null;
            foreach (Selectable item in items)
            {
                Transform parent = item.transform.parent;
                Transform group = parent.GetComponent<HorizontalLayoutGroup>() != null ? parent : null;
                if (group == null || group != lastGroup)
                {
                    rows.Add(new List<Selectable>());
                }

                rows[rows.Count - 1].Add(item);
                lastGroup = group;
            }

            return rows;
        }

        private GameObject FirstItem()
        {
            if (first != null && items.Contains(first))
            {
                return first.gameObject;
            }

            return items.Count > 0 ? items[0].gameObject : null;
        }
    }
}
