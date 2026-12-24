using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 遊んでいる間に出すボタンを、キーとゲームパッドでも押せるようにする。「1手戻す」「ヒント」などのボタンに付ける。
    /// 音と縮む動きも、マウスや指で押したときと同じになる。
    /// ポーズ中と、負けたときの窓などの後ろに隠れている間は効かない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class UiShortcut : MonoBehaviour
    {
        [SerializeField, Tooltip("ボタンを押したことにする操作。InputSystem_Actions に足して「Player/Undo」のように書く")]
        private string actionName = string.Empty;

        private Button button;
        private InputAction action;

        private void Start()
        {
            button = GetComponent<Button>();
            action = InputSystem.actions.FindAction(actionName);
            if (action == null)
            {
                Debug.LogError($"{name} の UiShortcut に書いた「{actionName}」が InputSystem_Actions に無い", this);
            }
        }

        private void Update()
        {
            if (action != null && action.WasPressedThisFrame() && IsByKeyOrPad() && button.IsInteractable() && IsReachable()
                && !GameTime.IsPaused && !UiInput.IsTyping && !ScreenFader.IsLeaving)
            {
                ExecuteEvents.Execute(gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            }
        }

        // Player/Attack のようにマウスと指の入った操作もある。画面を押した分はボタンが自分で受けるので、ここでは数えない。
        private bool IsByKeyOrPad()
        {
            return action.controls.Any(control =>
                !(control.device is Pointer) && control is ButtonControl { wasPressedThisFrame: true });
        }

        // 真ん中をマウスで押したら、このボタンに当たるか。
        private bool IsReachable()
        {
            var rect = (RectTransform)transform;
            Camera view = GetComponentInParent<BaseRaycaster>().eventCamera;
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(view, rect.TransformPoint(rect.rect.center))
            };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            return hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(transform);
        }
    }
}
