#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif

#if UNITY_ENGINE
using UnityEngine;
using Quaternion = System.Numerics.Quaternion;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Converts rotations between Unity and System.Numerics and compares quaternion values.
    /// </summary>
    public static class QuaternionExtensions
    {
        /// <summary>
        /// Converts a Unity rotation to a System.Numerics quaternion without changing its components.
        /// </summary>
        public static Quaternion ToNative(this UnityEngine.Quaternion value) => new(value.x, value.y, value.z, value.w);
        /// <summary>
        /// Converts a System.Numerics rotation to a Unity quaternion without changing its components.
        /// </summary>
        public static UnityEngine.Quaternion ToUnity(this Quaternion value) => new(value.X, value.Y, value.Z, value.W);

        /// <summary>
        /// Calculates the angular speed needed to reach a rotation.
        /// </summary>
        /// <param name="a">The starting rotation.</param>
        /// <param name="goal">The target rotation.</param>
        /// <param name="durationSeconds">The duration of one interval in seconds.</param>
        /// <param name="angle">The angular distance in degrees.</param>
        /// <param name="interval">The number of intervals available to rotate.</param>
        /// <param name="tolerance">Reserved for compatibility. This method always measures the precise angle.</param>
        /// <returns>The angular speed in degrees per second.</returns>
        public static float GetRate(this UnityEngine.Quaternion a, UnityEngine.Quaternion goal, float durationSeconds, out float angle, uint interval = 1, float tolerance = 0f)
        {
            angle = a.Angle(goal, true);
            return angle / (durationSeconds * interval);
        }

        /// <summary>
        /// Subtracts quaternion b from quaternion a.
        /// </summary>
        public static UnityEngine.Quaternion Subtract(this UnityEngine.Quaternion a, UnityEngine.Quaternion b) => UnityEngine.Quaternion.Inverse(b) * a;

        /// <summary>
        /// Adds quaternion b onto quaternion a.
        /// </summary>
        public static UnityEngine.Quaternion Add(this UnityEngine.Quaternion a, UnityEngine.Quaternion b) => a * b;

        /// <summary>
        /// Compares two rotations.
        /// </summary>
        /// <param name="a">The first rotation.</param>
        /// <param name="b">The second rotation.</param>
        /// <param name="isPrecise">True to require exact equality of all four components. False to use Unity’s rotation comparison.</param>
        /// <returns>True if the rotations match under the chosen comparison.</returns>
        public static bool Matches(this UnityEngine.Quaternion a, UnityEngine.Quaternion b, bool isPrecise = false)
        {
            if (isPrecise)
                return a.w == b.w && a.x == b.x && a.y == b.y && a.z == b.z;
            return a == b;
        }

        /// <summary>
        /// Measures the angle between two rotations.
        /// </summary>
        /// <param name="a">The first rotation.</param>
        /// <param name="b">The second rotation.</param>
        /// <param name="isPrecise">True to compute the angle without Unity’s near-equality tolerance.</param>
        /// <returns>The angular distance in degrees.</returns>
        public static float Angle(this UnityEngine.Quaternion a, UnityEngine.Quaternion b, bool isPrecise = false)
        {
            if (isPrecise)
            {
                // This is run Unitys implementation without the error tolerance.
                float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
                return Mathf.Acos(Mathf.Min(Mathf.Abs(dot), 1f)) * 2f * 57.29578f;
            }

            return UnityEngine.Quaternion.Angle(a, b);
        }
    }
}

#endif