using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace Unity2DTemplate
{
    /// <summary>最後に使った操作の道具。画面の下に出すキーの案内を選ぶのに使う。</summary>
    public enum UiInputDevice
    {
        Keyboard = 0,
        Gamepad = 1,
        Touch = 2
    }

    /// <summary>
    /// 画面の「戻る」と「ポーズ」の入力。
    /// ポーズのキーやボタンは、設定メニューのプレハブ（SettingsMenu）の「Pause Action」で決める。
    /// </summary>
    public static class UiInput
    {
        private static InputAction pause;
        private static int cancelUsedFrame;

        /// <summary>最後に使った操作の道具。</summary>
        public static UiInputDevice Device { get; private set; }

        /// <summary>ポーズのキーかボタンが、このフレームに押されたか。</summary>
        public static bool PausePressed => pause != null && pause.WasPressedThisFrame();

        private static InputSystemUIInputModule Module =>
            EventSystem.current != null && EventSystem.current.TryGetComponent(out InputSystemUIInputModule module)
                ? module
                : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            pause = null;
            cancelUsedFrame = -1;
            Device = Application.isMobilePlatform ? UiInputDevice.Touch : UiInputDevice.Keyboard;
        }

        /// <summary>
        /// ポーズの入力を受け付け始める。画面が開いたら1回呼び、閉じるときに StopPause を呼ぶ。
        /// </summary>
        public static void StartPause(InputAction action)
        {
            pause = action;
            pause?.Enable();
        }

        public static void StopPause()
        {
            pause?.Disable();
            pause = null;
        }

        /// <summary>
        /// 「戻る」がこのフレームに押されていれば受け取る。1回押して閉じる画面は1枚だけにする。
        /// Esc はポーズと兼用なので、ポーズのほうへ回す。
        /// </summary>
        public static bool TakeCancel()
        {
            InputSystemUIInputModule module = Module;
            if (cancelUsedFrame == Time.frameCount || module == null || module.cancel == null
                || !module.cancel.action.WasPressedThisFrame() || PausePressed)
            {
                return false;
            }

            cancelUsedFrame = Time.frameCount;
            return true;
        }

        /// <summary>
        /// 最後に使った道具を調べ直す。
        /// マウスが少し動いただけや、スティックのわずかな傾きでは切り替えない。
        /// </summary>
        public static void RefreshDevice()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                Device = UiInputDevice.Touch;
            }
            else if ((Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
            {
                Device = UiInputDevice.Keyboard;
            }
            else if (GamepadPressed())
            {
                Device = UiInputDevice.Gamepad;
            }
        }

        private static bool GamepadPressed()
        {
            foreach (Gamepad pad in Gamepad.all)
            {
                if (pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame
                    || pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame
                    || pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame
                    || pad.dpad.up.wasPressedThisFrame || pad.dpad.down.wasPressedThisFrame
                    || pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame
                    || pad.leftStick.up.wasPressedThisFrame || pad.leftStick.down.wasPressedThisFrame
                    || pad.leftStick.left.wasPressedThisFrame || pad.leftStick.right.wasPressedThisFrame)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
