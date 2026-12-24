using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;

namespace Unity2DTemplate
{
    /// <summary>
    /// スマホの画面に出すスティックとボタン。指で遊んでいる間だけ出し、ボタンの並びが開いている間は隠す。
    /// 押すとゲームパッドを動かしたのと同じになるので、遊びのコードは Player の Move や Jump を読むだけでよい。
    /// ボタンの文字は「ジャンプ」のように、することに変える。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TouchPad : MonoBehaviour
    {
        [SerializeField, Tooltip("出したり隠したりする物。スティックとボタンは全部この中に置く")] private GameObject controls;

        private RectTransform[] knobs;
        private Vector2[] knobHomes;
        private ThemedColor[][] ringColors;
        private OnScreenButton[] buttons;
        private ThemedColor[][] buttonColors;

        private void Awake()
        {
            knobs = System.Array.ConvertAll(
                controls.GetComponentsInChildren<OnScreenStick>(true), stick => (RectTransform)stick.transform);
            knobHomes = System.Array.ConvertAll(knobs, knob => knob.anchoredPosition);
            ringColors = System.Array.ConvertAll(knobs, knob => knob.parent.GetComponents<ThemedColor>());
            buttons = controls.GetComponentsInChildren<OnScreenButton>(true);
            buttonColors = System.Array.ConvertAll(buttons, button => button.GetComponentsInChildren<ThemedColor>(true));
            controls.SetActive(false);
        }

        private void Update()
        {
            bool shows = UiInput.Device == UiInputDevice.Touch && !UiMenu.IsAnyOpen;
            if (controls.activeSelf != shows)
            {
                controls.SetActive(shows);

                // 倒している間に隠れると、つまみが真ん中へ戻らない。
                for (int i = 0; i < knobs.Length; i++)
                {
                    knobs[i].anchoredPosition = knobHomes[i];
                }
            }

            // つまみは親指に隠れるので、倒している間は輪も光らせる。
            for (int i = 0; i < knobs.Length; i++)
            {
                Light(ringColors[i], knobs[i].anchoredPosition != knobHomes[i]);
            }

            for (int i = 0; i < buttons.Length; i++)
            {
                Light(buttonColors[i], buttons[i].control is ButtonControl button && button.isPressed);
            }
        }

        private static void Light(ThemedColor[] colors, bool isUsed)
        {
            foreach (ThemedColor color in colors)
            {
                color.SetSelectedAmount(isUsed ? 1f : 0f);
            }
        }
    }
}
