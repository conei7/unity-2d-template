using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// ボタンや行の並びを、キーボードかゲームパッドだけで操作できるようにする。1つの画面に1つだけ、全部のボタンの親に付ける。
    /// 開いたとき最初の項目を選び、端まで行くと反対の端へ回る。項目が増減すると、次のフレームで並びを作り直す。
    /// 押せない項目は通らない。選んでいる間に押せなくなった項目は、プレイヤーが動かすまで選んだままにする。
    /// HorizontalLayoutGroup で横に並べた項目どうしは、左右キーで移る。
    /// ステージ選択のような格子は、GridLayoutGroup の Constraint を Fixed Column Count にすると列の数が伝わる。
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
        [SerializeField, Min(0f), Tooltip("開いてからこの秒数は何も受け付けない。結果の画面を連打で飛ばさないために使う")]
        private float acceptAfterSeconds;
        [SerializeField, Tooltip("受け付けない間、マウスと指も止める。上の秒数が 0 なら空でよい")] private CanvasGroup pointerBlocker;
        [SerializeField, Tooltip("この画面から別の画面へ移って戻ってきたとき、前の項目から始める。「戻る」で出たあとは最初の項目から始まる")]
        private bool returnsToLastItem;

        private static readonly List<UiMenu> OpenMenus = new List<UiMenu>();

        // 別の画面へ移ったときに選んでいた項目の名前。シーンの名前で引く。
        private static readonly Dictionary<string, string> LastItems = new Dictionary<string, string>();

        private readonly List<Selectable> items = new List<Selectable>();
        private readonly List<Selectable> found = new List<Selectable>();
        private Selectable selectedItem;
        private string lastItem;
        private int selectedPlace;
        private Vector2? firstPointerPosition;
        private float waitSeconds;
        private bool ignoresHeldMove;

        /// <summary>
        /// プレイヤーではなく並びのほうが項目を選んだフレーム。
        /// 画面を開いただけで「選んだ音」が鳴らないように、音を鳴らす側が見る。
        /// </summary>
        public static int AutoSelectedFrame { get; private set; }

        /// <summary>
        /// 開いたとき最初に選ぶ項目。空なら先頭。
        /// ステージ選択で、次に遊ぶステージを選んでおくときなどに Start で入れる。前に選んでいた項目よりこちらを使う。
        /// </summary>
        public Selectable First
        {
            get => first;
            set
            {
                first = value;
                lastItem = null;
            }
        }

        /// <summary>この並びで今選んでいる項目。まだ無ければ null。</summary>
        public GameObject Current => selectedItem != null ? selectedItem.gameObject : null;

        /// <summary>ポーズやステージ選択のような並びが、どれか1つでも開いているか。</summary>
        public static bool IsAnyOpen => OpenMenus.Count > 0;

        /// <summary>重ねて開いた中で一番手前の並び。1つも開いていなければ null。</summary>
        public static UiMenu Front => IsAnyOpen ? OpenMenus[OpenMenus.Count - 1] : null;

        /// <summary>重ねて開いた中で一番手前か。操作を受けるのは手前の並びだけ。</summary>
        public bool IsFront => Front == this;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOpenMenus()
        {
            OpenMenus.Clear();
            AutoSelectedFrame = -1;
            ForgetLastItems();
        }

        internal static void ForgetLastItems()
        {
            LastItems.Clear();
        }

        private void OnEnable()
        {
            OpenMenus.Add(this);
            selectedItem = null;
            lastItem = returnsToLastItem && LastItems.TryGetValue(gameObject.scene.name, out string item) ? item : null;
            selectedPlace = -1;
            firstPointerPosition = null;
            ignoresHeldMove = true;
            Rebuild();
            SetWait(acceptAfterSeconds);

            // 後ろの画面の項目を選んだままにすると、この画面が選び直すまでの間に押される。
            Select(EventSystem.current, null);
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
            if (returnsToLastItem)
            {
                LastItems[gameObject.scene.name] = selectedItem != null && selectedItem != back ? selectedItem.name : null;
            }

            // 閉じた並びの項目を選んだままにすると、次に開いたとき最初の項目から始まらない。
            EventSystem events = EventSystem.current;
            if (events != null && Current != null && events.currentSelectedGameObject == Current)
            {
                Select(events, null);
            }
        }

        private void Update()
        {
            bool isWaiting = waitSeconds > 0f;
            if (isWaiting)
            {
                SetWait(waitSeconds - GameTime.RealDeltaTime);
            }

            EventSystem events = EventSystem.current;
            if (!IsFront || events == null)
            {
                return;
            }

            if (isWaiting)
            {
                Select(events, null);
                return;
            }

            // Alt+Enter は全画面の切り替えなので、ボタンを押したことにしない。
            if (!ScreenFader.IsLeaving)
            {
                events.sendNavigationEvents = !UiInput.IsAltHeld;
            }

            if (back != null && back.isActiveAndEnabled && back.IsInteractable()
                && !ScreenFader.IsLeaving && UiInput.TakeCancel())
            {
                // 「もどる」を選んで押したのと同じに見せる。
                selectedItem = back;
                AutoSelectedFrame = Time.frameCount;
                Select(events, Current);
                ExecuteEvents.Execute(Current, new BaseEventData(events), ExecuteEvents.submitHandler);
                return;
            }

            if (HasChanged())
            {
                Rebuild();
            }

            KeepSelection(events);
        }

        // いつも1つだけ選ばれているようにする。
        private void KeepSelection(EventSystem events)
        {
            // 移動しながらポーズしたとき、押したままの方向で「つづける」から動かないようにする。一度離せばふつうに動く。
            ignoresHeldMove = ignoresHeldMove && UiInput.IsMoveHeld;

            GameObject selected = events.currentSelectedGameObject;
            bool isInMenu = selected != null && selected.transform.IsChildOf(transform);
            if (isInMenu && !(ignoresHeldMove && selectedItem != null)
                && selected.TryGetComponent(out Selectable item) && CanStayOn(item))
            {
                selectedItem = item;
                return;
            }

            if (!CanStayOn(selectedItem))
            {
                selectedItem = ItemInstead();
            }

            if (Current != selected)
            {
                AutoSelectedFrame = Time.frameCount;
                Select(events, Current);
            }
        }

        private void SetWait(float seconds)
        {
            waitSeconds = seconds;
            if (pointerBlocker != null)
            {
                pointerBlocker.blocksRaycasts = seconds <= 0f;
            }
        }

        private static void Select(EventSystem events, GameObject target)
        {
            if (events != null && events.currentSelectedGameObject != target)
            {
                events.SetSelectedGameObject(target);
            }
        }

        private static bool CanSelect(Selectable item)
        {
            return item != null && item.isActiveAndEnabled && item.IsInteractable();
        }

        // 品物を買ってお金が足りなくなったときのように、押した項目がそのまま押せなくなることがある。
        // そこで選択を隣へ移すと、続けて押したときに違う物を買ってしまう。
        private bool CanStayOn(Selectable item)
        {
            return CanSelect(item)
                || (item != null && item == selectedItem && item.isActiveAndEnabled && !item.interactable);
        }

        private void Rebuild()
        {
            int place = items.IndexOf(selectedItem);
            if (place >= 0)
            {
                selectedPlace = place;
            }

            FindItems(items);
            List<List<(Selectable item, int column)>> rows = SplitIntoRows();
            for (int i = 0; i < rows.Count; i++)
            {
                List<(Selectable item, int column)> row = rows[i];
                List<(Selectable item, int column)> above = rows[(i + rows.Count - 1) % rows.Count];
                List<(Selectable item, int column)> below = rows[(i + 1) % rows.Count];
                for (int k = 0; k < row.Count; k++)
                {
                    row[k].item.navigation = new Navigation
                    {
                        mode = Navigation.Mode.Explicit,
                        selectOnUp = rows.Count > 1 ? ItemToEnter(above, row[k].column) : null,
                        selectOnDown = rows.Count > 1 ? ItemToEnter(below, row[k].column) : null,
                        selectOnLeft = row.Count > 1 ? row[(k + row.Count - 1) % row.Count].item : null,
                        selectOnRight = row.Count > 1 ? row[(k + 1) % row.Count].item : null
                    };
                }
            }
        }

        // 選べる項目を上から順に集める。Navigation が None の物（スクロールバーなど）は並びに入れない。
        private void FindItems(List<Selectable> result)
        {
            GetComponentsInChildren(false, result);
            result.RemoveAll(item => !CanStayOn(item) || item.navigation.mode == Navigation.Mode.None);
        }

        private bool HasChanged()
        {
            FindItems(found);
            bool isSame = found.Count == items.Count;
            for (int i = 0; isSame && i < found.Count; i++)
            {
                isSame = ReferenceEquals(found[i], items[i]);
            }

            return !isSame;
        }

        // 同じ列か、無ければ一番近い列へ移る。1つだけの段から入るときは、格子なら左端、横の並びなら右端を選ぶ。
        // 横の並びの右端には「とじる」のような押しても困らない項目を置く。
        private static Selectable ItemToEnter(List<(Selectable item, int column)> row, int column)
        {
            if (column < 0)
            {
                bool isGrid = row[0].item.transform.parent.TryGetComponent(out GridLayoutGroup _);
                return row[isGrid ? 0 : row.Count - 1].item;
            }

            (Selectable item, int column) nearest = row[0];
            foreach ((Selectable item, int column) candidate in row)
            {
                if (Mathf.Abs(candidate.column - column) < Mathf.Abs(nearest.column - column))
                {
                    nearest = candidate;
                }
            }

            return nearest.item;
        }

        // 横に並べた項目は1段にまとめる。ほかは1つで1段。
        private List<List<(Selectable item, int column)>> SplitIntoRows()
        {
            var rows = new List<List<(Selectable item, int column)>>();
            (Transform group, int line) last = default;
            foreach (Selectable item in items)
            {
                (Transform group, int line, int column) = PlaceInGroup(item.transform);
                if (group == null || (group, line) != last)
                {
                    rows.Add(new List<(Selectable item, int column)>());
                }

                rows[rows.Count - 1].Add((item, column));
                last = (group, line);
            }

            return rows;
        }

        // 横の並びか格子の中なら、その親と、上から何段目の左から何列目か。どちらでもなければ列は -1。
        private static (Transform group, int line, int column) PlaceInGroup(Transform item)
        {
            Transform parent = item.parent;
            bool isRow = parent.TryGetComponent(out HorizontalLayoutGroup _);
            bool isGrid = parent.TryGetComponent(out GridLayoutGroup grid)
                && grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount;
            if (!isRow && !isGrid)
            {
                return (null, 0, -1);
            }

            // 押せない項目も場所は取るので、見えている物を全部数える。
            int before = 0;
            for (int i = 0; i < item.GetSiblingIndex(); i++)
            {
                before += parent.GetChild(i).gameObject.activeSelf ? 1 : 0;
            }

            return isGrid
                ? (parent, before / grid.constraintCount, before % grid.constraintCount)
                : (parent, 0, before);
        }

        // 選んでいた項目が無くなったら、同じ場所に来た項目を選ぶ。まだ何も選んでいなければ最初の項目。
        private Selectable ItemInstead()
        {
            if (items.Count == 0)
            {
                return null;
            }

            if (selectedPlace >= 0)
            {
                return items[Mathf.Min(selectedPlace, items.Count - 1)];
            }

            Selectable last = items.Find(item => item.name == lastItem);
            return last != null ? last
                : first != null && items.Contains(first) ? first
                : items[0];
        }
    }
}
