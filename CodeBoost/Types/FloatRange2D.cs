using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace CodeBoost.Types;

/// <summary>
/// Defines independent floating-point limits for the X and Y axes.
/// </summary>
[Serializable]
public struct FloatRange2D
{
    /// <summary>
    /// The permitted range of X coordinates.
    /// </summary>
    public FloatRange X;
    /// <summary>
    /// The permitted range of Y coordinates.
    /// </summary>
    public FloatRange Y;

    /// <summary>
    /// Creates a range from separate horizontal and vertical limits.
    /// </summary>
    /// <param name="x">The horizontal range.</param>
    /// <param name="y">The vertical range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FloatRange2D(FloatRange x, FloatRange y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Creates a range from the lower and upper limits on each axis.
    /// </summary>
    /// <param name="xMin">The lower X limit.</param>
    /// <param name="xMax">The upper X limit.</param>
    /// <param name="yMin">The lower Y limit.</param>
    /// <param name="yMax">The upper Y limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FloatRange2D(float xMin, float xMax, float yMin, float yMax)
    {
        X = new(xMin, xMax);
        Y = new(yMin, yMax);
    }

    /// <summary>
    /// Clamps both coordinates to their respective ranges.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Clamp(Vector2 original) => new(ClampX(original.X), ClampY(original.Y));

    /// <summary>
    /// Clamps X and Y to their respective ranges and preserves Z.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector3 Clamp(Vector3 original) => new(ClampX(original.X), ClampY(original.Y), original.Z);

    /// <summary>
    /// Clamps a coordinate to the X range.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float ClampX(float original) => Polyfill.Clamp(original, X.Minimum, X.Maximum);

    /// <summary>
    /// Clamps a coordinate to the Y range.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float ClampY(float original) => Polyfill.Clamp(original, Y.Minimum, Y.Maximum);
}