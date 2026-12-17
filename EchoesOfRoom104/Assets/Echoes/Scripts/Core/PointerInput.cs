using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Echoes
{
    /// <summary>
    /// Единая точка чтения мыши/тача. Работает и с новой Input System, и со старым Input Manager.
    /// </summary>
    public static class PointerInput
    {
        public static Vector2 Position
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var touch = Touchscreen.current;
                if (touch != null && (touch.primaryTouch.press.isPressed || touch.primaryTouch.press.wasReleasedThisFrame))
                    return touch.primaryTouch.position.ReadValue();
                return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
                return Input.mousePosition;
#endif
            }
        }

        public static bool PressedThisFrame
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                bool touch = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
                return mouse || touch;
#else
                return Input.GetMouseButtonDown(0);
#endif
            }
        }

        public static bool ReleasedThisFrame
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                bool mouse = Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
                bool touch = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame;
                return mouse || touch;
#else
                return Input.GetMouseButtonUp(0);
#endif
            }
        }
    }
}
