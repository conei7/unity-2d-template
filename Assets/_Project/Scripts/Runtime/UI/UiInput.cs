using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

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
    /// 画面の「戻る」と「ポーズ」の入力と、画面を押して遊ぶときの助け。
    /// ポーズのキーやボタンは、設定メニューのプレハブ（SettingsMenu）の「Pause Action」で決める。
    /// </summary>
    public static class UiInput
    {
        // 画面に出したスティックやボタン（On-Screen Stick など）は、この印の付いた仮のゲームパッドになる。
        private static readonly InternedString OnScreenUsage = new InternedString("OnScreen");

        private static InputAction pause;
        private static int cancelUsedFrame;
        private static int typingFrame;
        private static ButtonControl heldButton;
        private static Vector2Control heldPoint;
        private static uint? heldUpdate;

        /// <summary>最後に使った操作の道具。</summary>
        public static UiInputDevice Device { get; private set; }

        /// <summary>
        /// ポーズのキーかボタンが、このフレームに押されたか。
        /// Esc は「戻る」も兼ねるので、「戻る」として使ったフレームでは false になる。
        /// </summary>
        public static bool PausePressed =>
            pause != null && pause.WasPressedThisFrame() && cancelUsedFrame != Time.frameCount && !IsTyping;

        /// <summary>
        /// マウスか指がボタンなどの上にあるか。画面を押して遊ぶゲームでは、押した瞬間に Update で確かめる。
        /// true のときはボタンへの操作なので、ゲームの操作として扱わない。
        /// 指を1本ずつ調べるゲームでは <see cref="IsTouchOverUi"/> を使う。
        /// </summary>
        public static bool IsPointerOverUi
        {
            get
            {
                // ほかの指が触れたままのこともあるので、今触れた指を見る。
                if (Touchscreen.current != null)
                {
                    foreach (TouchControl touch in Touchscreen.current.touches)
                    {
                        if (touch.press.wasPressedThisFrame)
                        {
                            return IsTouchOverUi(touch.touchId.ReadValue());
                        }
                    }
                }

                return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            }
        }

        /// <summary>方向キーかスティックが倒れているか。画面の移動に使う分だけを見る。</summary>
        internal static bool IsMoveHeld =>
            Module != null && Module.move != null && Module.move.action.ReadValue<Vector2>() != Vector2.zero;

        internal static bool IsAltHeld => Keyboard.current != null && Keyboard.current.altKey.isPressed;

        // 文字を入れている間のキーは、「戻る」や「ポーズ」として扱わない。
        // Esc で入力をやめると、調べるより先に入力欄から外れるので、前のフレームも見る。
        internal static bool IsTyping => typingFrame >= Time.frameCount - 1;

        private static InputSystemUIInputModule Module =>
            EventSystem.current != null && EventSystem.current.TryGetComponent(out InputSystemUIInputModule module)
                ? module
                : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetState()
        {
            pause = null;
            cancelUsedFrame = -1;
            typingFrame = -2;
            heldButton = null;
            heldUpdate = null;
            Device = Application.isMobilePlatform ? UiInputDevice.Touch : UiInputDevice.Keyboard;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        // 次のシーンの EventSystem は、マウスが動くまで場所を知らない。
        // 入れ直すと今の場所がもう一度届くので、動かさずに押しても効く。
        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            heldButton = null;
            if (Module != null && Module.point != null)
            {
                Module.point.action.Disable();
                Module.point.action.Enable();
            }
        }

        /// <summary>その指がボタンなどの上にあるか。両手の親指で遊ぶゲームなどで使う。</summary>
        public static bool IsTouchOverUi(int touchId)
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touchId);
        }

        /// <summary>
        /// 画面を押している所。マウスの左ボタンか、最後に触れた指の場所を返す。押していなければ false。
        /// Update か FixedUpdate で毎回呼ぶ。ボタンなどの上で押し始めたものは除く。
        /// </summary>
        public static bool TryGetHeldPoint(out Vector2 point)
        {
            FollowHeldPoint();
            point = heldButton != null ? heldPoint.ReadValue() : default;
            return heldButton != null;
        }

        private static void FollowHeldPoint()
        {
            // フレームではなく、入力が届いた回数で数える。FixedUpdate は、そのフレームの入力が届くより先に動く。
            if (heldUpdate == InputState.updateCount)
            {
                return;
            }

            heldUpdate = InputState.updateCount;
            // 押したフレームのうちに離した軽い一押しも、1フレームだけは返す。押したまま抜いたマウスは忘れる。
            if (!FindNewPress() && heldButton != null && (!heldButton.device.added || !heldButton.isPressed))
            {
                heldButton = null;
            }
        }

        private static bool FindNewPress()
        {
            bool found = false;
            if (Touchscreen.current != null)
            {
                foreach (TouchControl touch in Touchscreen.current.touches)
                {
                    if (touch.press.wasPressedThisFrame && !IsTouchOverUi(touch.touchId.ReadValue()))
                    {
                        heldButton = touch.press;
                        heldPoint = touch.position;
                        found = true;
                    }
                }
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
                && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            {
                heldButton = Mouse.current.leftButton;
                heldPoint = Mouse.current.position;
                found = true;
            }

            return found;
        }

        /// <summary>ポーズの入力を受け付け始める。終わるときに <see cref="StopPause"/> を呼ぶ。</summary>
        public static void StartPause(InputAction action)
        {
            pause = action;
            pause?.Enable();
        }

        public static void StopPause(InputAction action)
        {
            action?.Disable();
            if (pause == action)
            {
                pause = null;
            }
        }

        /// <summary>
        /// 「戻る」がこのフレームに押されていれば受け取る。1回押して閉じる画面は1枚だけにする。
        /// </summary>
        public static bool TakeCancel()
        {
            InputSystemUIInputModule module = Module;
            if (cancelUsedFrame == Time.frameCount || IsTyping || module == null || module.cancel == null
                || !module.cancel.action.WasPressedThisFrame())
            {
                return false;
            }

            cancelUsedFrame = Time.frameCount;
            return true;
        }

        /// <summary>
        /// 最後に使った道具・押している所・文字を入れている途中かを調べ直す。毎フレーム呼ぶ。
        /// マウスが少し動いただけや、スティックのわずかな傾きでは道具を切り替えない。
        /// </summary>
        public static void Refresh()
        {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected != null && selected.TryGetComponent(out TMP_InputField field) && field.isFocused)
            {
                typingFrame = Time.frameCount;
            }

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

            // 押した瞬間しか分からないので、ゲームが止まっている間も見ておく。
            // 「つづける」を押してから動き出すまでに置いた指も、そのまま使える。
            FollowHeldPoint();
        }

        private static bool GamepadPressed()
        {
            foreach (Gamepad pad in Gamepad.all)
            {
                if (pad.usages.Contains(OnScreenUsage))
                {
                    continue;
                }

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
