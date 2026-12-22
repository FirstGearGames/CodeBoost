#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
#if NEW_INPUTSYSTEM
namespace CodeBoost.Unity.Extensions
{
    public static class NewInput
    {
        /// <summary>
        /// The current Keyboard.
        /// </summary>
        public static Keyboard Keyboard => Keyboard.current;
        /// <summary>
        /// The current Mouse.
        /// </summary>
        public static Mouse Mouse => Mouse.current;

        /// <summary>
        /// Returns whether a key is held on the current keyboard.
        /// </summary>
        public static bool GetKeyHeld(Key key)
        {
            return (Keyboard is not null) ? Keyboard[key].isPressed : false;
        }

        /// <summary>
        /// The former name of <see cref="GetKeyHeld"/>.
        /// </summary>
        [System.Obsolete("GetButtonHeld was renamed to GetKeyHeld; use GetKeyHeld instead.")]
        public static bool GetButtonHeld(Key key) => GetKeyHeld(key);

        /// <summary>
        /// Returns whether a key is pressed on the current keyboard.
        /// </summary>
        public static bool GetKeyPressed(Key key)
        {
            return (Keyboard is not null) ? Keyboard[key].wasPressedThisFrame : false;
        }

        /// <summary>
        /// The former name of <see cref="GetKeyPressed"/>.
        /// </summary>
        [System.Obsolete("GetButtonPressed was renamed to GetKeyPressed; use GetKeyPressed instead.")]
        public static bool GetButtonPressed(Key key) => GetKeyPressed(key);

        /// <summary>
        /// Returns whether a key is released on the current keyboard.
        /// </summary>
        public static bool GetKeyReleased(Key key)
        {
            return (Keyboard is not null) ? Keyboard[key].wasReleasedThisFrame : false;
        }

        /// <summary>
        /// The former name of <see cref="GetKeyReleased"/>.
        /// </summary>
        [System.Obsolete("GetButtonReleased was renamed to GetKeyReleased; use GetKeyReleased instead.")]
        public static bool GetButtonReleased(Key key) => GetKeyReleased(key);
    }

    public static class MouseExtensions
    {
        public static Vector3 GetPosition(this Mouse m)
        {
            return m.position.ReadValue();
        }
    }

    public static class KeyboardExtensions
    {
        public static bool GetKeyPressed(this Keyboard keyboard, Key key)
        {
            return keyboard[key].wasPressedThisFrame;
        }

        public static bool GetKeyHeld(this Keyboard keyboard, Key key)
        {
            return keyboard[key].isPressed;
        }

        public static bool GetKeyReleased(this Keyboard keyboard, Key key)
        {
            return keyboard[key].wasReleasedThisFrame;
        }
    }

    public static class InputActionMapExtensions
    {
        public static float GetAxisRaw(this InputActionMap map, string negativeName, string positiveName)
        {
            return map.GetAxisRaw(negativeName, positiveName, out _);
        }

        public static float GetAxisRaw(this InputActionMap map, string negativeName, string positiveName, out bool found)
        {
            found = false;
            InputAction negativeIa = map.FindAction(negativeName);
            InputAction positiveIa = map.FindAction(positiveName);
            if (negativeIa is null || positiveIa is null)
                return 0f;

            found = true;
            bool isNegativePressed = negativeIa.IsPressed();
            bool isPositivePressed = positiveIa.IsPressed();
            /* If both are pressed then they cancel each other out.
             * And if neither are pressed then result is naturally
             * 0f. */
            if (isNegativePressed == isPositivePressed)
                return 0f;
            else if (isNegativePressed)
                return -1f;
            else
                return 1f;
        }

        public static float GetAxisRaw(this InputActionMap map, string inputName)
        {
            return map.GetAxisRaw(inputName, out _);
        }

        public static float GetAxisRaw(this InputActionMap map, string inputName, out bool found)
        {
            found = false;
            InputAction ia = map.FindAction(inputName);
            if (ia is null)
                return 0f;

            found = true;
            float axis = ia.ReadValue<float>();
            if (axis == 0f)
                return 0f;
            else
                return Mathf.Sign(axis);
        }

        public static bool GetButtonHeld(this InputActionMap map, string inputName)
        {
            InputAction ia = map.FindAction(inputName);
            return (ia is null) ? false : ia.IsPressed();
        }

        public static bool GetButtonPressed(this InputActionMap map, string inputName)
        {
            InputAction ia = map.FindAction(inputName);
            return (ia is null) ? false : ia.WasPressedThisFrame();
        }

        public static bool GetButtonReleased(this InputActionMap map, string inputName)
        {
            InputAction ia = map.FindAction(inputName);
            return (ia is null) ? false : ia.WasReleasedThisFrame();
        }

        public static float GetAxisRaw(InputAction negativeIa, InputAction positiveIa)
        {
            return GetAxisRaw(negativeIa, positiveIa, out _);
        }

        public static float GetAxisRaw(InputAction negativeIa, InputAction positiveIa, out bool found)
        {
            found = false;
            if (negativeIa is null || positiveIa is null)
                return 0f;

            found = true;
            bool isNegativePressed = negativeIa.IsPressed();
            bool isPositivePressed = positiveIa.IsPressed();
            /* If both are pressed then they cancel each other out.
             * And if neither are pressed then result is naturally
             * 0f. */
            if (isNegativePressed == isPositivePressed)
                return 0f;
            else if (isNegativePressed)
                return -1f;
            else
                return 1f;
        }

        public static float GetAxisRaw(this InputAction ia)
        {
            return GetAxisRaw(ia, out _);
        }

        public static float GetAxisRaw(this InputAction ia, out bool found)
        {
            found = false;
            if (ia is null)
                return 0f;

            found = true;
            float axis = ia.ReadValue<float>();
            if (axis == 0f)
                return 0f;
            else
                return Mathf.Sign(axis);
        }

        public static bool GetButtonHeld(this InputAction ia)
        {
            return (ia is null) ? false : ia.IsPressed();
        }

        public static bool GetButtonPressed(this InputAction ia)
        {
            return (ia is null) ? false : ia.WasPressedThisFrame();
        }

        public static bool GetButtonReleased(this InputAction ia)
        {
            return (ia is null) ? false : ia.WasReleasedThisFrame();
        }
    }
}
#endif
#endif