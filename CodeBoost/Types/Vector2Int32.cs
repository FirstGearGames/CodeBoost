using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace CodeBoost.Types;

/// <summary>
/// A vector of two 32-bit integers.
/// </summary>
[Serializable]
public struct Vector2Int32
{
    /// <summary>
    /// The X value.
    /// </summary>
    public int X;
    /// <summary>
    /// The Y value.
    /// </summary>
    public int Y;

    /// <summary>
    /// Creates a new Vector2Int32 using the specified values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2Int32(int x = 0, int y = 0)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Creates a new Vector2Int32 using the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2Int32(Vector2Int32 vector2Int32)
    {
        X = vector2Int32.X;
        Y = vector2Int32.Y;
    }

    /// <summary>
    /// Creates a new Vector2Int32 using the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2Int32(Vector2 vector2, MidpointRounding rounding)
    {
        X = (int)Math.Round(vector2.X, rounding);
        Y = (int)Math.Round(vector2.Y, rounding);
    }
}