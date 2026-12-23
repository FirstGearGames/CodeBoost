using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace CodeBoost;

internal static class Polyfill
{
    /// <summary>
    /// Returns the value limited to the specified minimum and maximum.
    /// </summary>
    public static int Clamp(int value, int min, int max) =>
#if NETSTANDARD2_0
        value < min ? min : value > max ? max : value;
#else
        Math.Clamp(value, min, max);
#endif

    /// <summary>
    /// Returns the value limited to the specified minimum and maximum.
    /// </summary>
    public static long Clamp(long value, long min, long max) =>
#if NETSTANDARD2_0
        value < min ? min : value > max ? max : value;
#else
        Math.Clamp(value, min, max);
#endif

    /// <summary>
    /// Returns the value limited to the specified minimum and maximum.
    /// </summary>
    public static float Clamp(float value, float min, float max) =>
#if NETSTANDARD2_0
        value < min ? min : value > max ? max : value;
#else
        Math.Clamp(value, min, max);
#endif

    /// <summary>
    /// Returns the value limited to the specified minimum and maximum.
    /// </summary>
    public static double Clamp(double value, double min, double max) =>
#if NETSTANDARD2_0
        value < min ? min : value > max ? max : value;
#else
        Math.Clamp(value, min, max);
#endif

    /// <summary>
    /// Returns the value limited to the specified minimum and maximum.
    /// </summary>
    public static byte Clamp(byte value, byte min, byte max) =>
#if NETSTANDARD2_0
        value < min ? min : value > max ? max : value;
#else
        Math.Clamp(value, min, max);
#endif

    /// <summary>
    /// Returns whether the type is a reference type or contains managed references.
    /// </summary>
    public static bool IsReferenceOrContainsReferences<T0>() =>
#if NETSTANDARD2_0
        ReferenceCheck<T0>.IsReferenceOrContainsReferences;
#else
        RuntimeHelpers.IsReferenceOrContainsReferences<T0>();
#endif

    /// <summary>
    /// Answers <see cref="IsReferenceOrContainsReferences{T0}"/> by walking the type, for the targets whose runtime does not expose
    /// <see cref="RuntimeHelpers.IsReferenceOrContainsReferences{T0}"/>.
    /// </summary>
    /// <typeparam name="T0">The type to inspect.</typeparam>
    /// <remarks>
    /// Compiled on every target even though only <c>NETSTANDARD2_0</c> dispatches to it, so it can be exercised by tests: they run on
    /// a target that takes the intrinsic instead, and a fallback that is only compiled where nothing can run it ships unproven. There
    /// is no cost to a target that does not use it, since a generic type's static constructor runs only if something touches it.
    /// </remarks>
    internal static class ReferenceCheck<T0>
    {
        /// <summary>
        /// True when <typeparamref name="T0"/> is a reference type, or a value type holding one anywhere in its layout.
        /// </summary>
        public static readonly bool IsReferenceOrContainsReferences = Compute(typeof(T0), []);

        private static bool Compute(Type type, HashSet<Type> visitedTypes)
        {
            if (!type.IsValueType)
                return true;

            /* A primitive holds a field of its own type: typeof(int) declares m_value as an int, so walking its fields without
             * stopping here recurses on int forever and takes the stack with it. Enums are the same story through their backing
             * field. */
            if (type.IsPrimitive || type.IsEnum)
                return false;

            // A struct can reach itself through a field of a struct that holds it, so a type already being walked answers false.
            if (!visitedTypes.Add(type))
                return false;

            foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (Compute(field.FieldType, visitedTypes))
                    return true;
            }

            return false;
        }
    }

#if NETSTANDARD2_0
    /// <summary>
    /// Removes the top item if one exists. An empty stack returns false and sets the result to its default value.
    /// </summary>
    public static bool TryPop<T0>(this Stack<T0> stack, out T0 result)
    {
        if (stack.Count == 0)
        {
            result = default!;
            return false;
        }

        result = stack.Pop();
        return true;
    }
#endif
}
