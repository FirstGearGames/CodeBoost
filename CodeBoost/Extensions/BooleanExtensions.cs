using System;
using System.Runtime.CompilerServices;

namespace CodeBoost.Extensions;

/// <summary>
/// Converts Boolean values to their integer representations.
/// </summary>
public static class BooleanExtensions
{
    /// <summary>
    /// Converts the supplied boolean to an integer.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns><c>1</c> when the value is <c>true</c>, otherwise <c>0</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt32(this bool value) => value ? 1 : 0;

    /// <summary>
    /// The former name of <see cref="ToInt32"/>.
    /// </summary>
    [Obsolete("ToInt was renamed to ToInt32; use ToInt32 instead.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(this bool value) => value.ToInt32();
}
