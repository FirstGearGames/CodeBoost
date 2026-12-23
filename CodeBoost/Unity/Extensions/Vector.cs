#if UNITY_ENGINE
using System.Numerics;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Converts vectors between Unity and System.Numerics while preserving component order.
    /// </summary>
    public static class VectorExtensions
    {
        /// <summary>
        /// Copies all four Unity vector components into a System.Numerics vector.
        /// </summary>
        public static Vector4 ToNative(this UnityEngine.Vector4 value) => new(value.x, value.y, value.z, value.w);
        
        /// <summary>
        /// Copies all four System.Numerics vector components into a Unity vector.
        /// </summary>
        public static UnityEngine.Vector4 ToUnity(this Vector4 value) =>  new(value.X, value.Y, value.Z, value.W);
        
        /// <summary>
        /// Copies all three Unity vector components into a System.Numerics vector.
        /// </summary>
        public static Vector3 ToNative(this UnityEngine.Vector3 value) => new(value.x, value.y, value.z);
        
        /// <summary>
        /// Copies all three System.Numerics vector components into a Unity vector.
        /// </summary>
        public static UnityEngine.Vector3 ToUnity(this Vector3 value) => new(value.X, value.Y, value.Z);
        
        /// <summary>
        /// Copies all two Unity vector components into a System.Numerics vector.
        /// </summary>
        public static Vector2 ToNative(this UnityEngine.Vector2 value) => new(value.x, value.y);
        
        /// <summary>
        /// Copies all two System.Numerics vector components into a Unity vector.
        /// </summary>
        public static UnityEngine.Vector2 ToUnity(this Vector2 value) => new(value.X, value.Y);
    }
}
#endif