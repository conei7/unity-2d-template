using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>名前・スイッチ・オンかオフの文字を並べた行。決定でも左右でも切り替わる。</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Toggle))]
    public sealed class UiToggleRow : MonoBehaviour, IMoveHandler
    {
        [SerializeField, Tooltip("オンのときに出すスイッチの絵")] private GameObject onMark;
        [SerializeField, Tooltip("オフのときに出すスイッチの絵")] private GameObject offMark;
        [SerializeField] private TMP_Text valueLabel;

        private Toggle toggle;

        private Toggle Toggle => toggle != null ? toggle : toggle = GetComponent<Toggle>();

        private void OnEnable()
        {
            Toggle.onValueChanged.AddListener(ShowValue);
            ShowValue(Toggle.isOn);
        }

        private void OnDisable()
        {
            Toggle.onValueChanged.RemoveListener(ShowValue);
        }

        public void SetIsOnWithoutNotify(bool isOn)
        {
            Toggle.SetIsOnWithoutNotify(isOn);
            ShowValue(isOn);
        }

        // 右でオン、左でオフ。決定と同じ道を通して、音と反応をそろえる。
        public void OnMove(AxisEventData eventData)
        {
            if ((eventData.moveDir == MoveDirection.Right && !Toggle.isOn)
                || (eventData.moveDir == MoveDirection.Left && Toggle.isOn))
            {
                ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.submitHandler);
            }
        }

        private void ShowValue(bool isOn)
        {
            onMark.SetActive(isOn);
            offMark.SetActive(!isOn);
            valueLabel.text = isOn ? "オン" : "オフ";
        }
    }
}
