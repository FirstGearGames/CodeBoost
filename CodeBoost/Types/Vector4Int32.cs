using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace CodeBoost.Types;

/// <summary>
/// A vector of four 32-bit integers.
/// </summary>
[Serializable]
public struct Vector4Int32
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
    /// The Z value.
    /// </summary>
    public int Z;
    /// <summary>
    /// The W value.
    /// </summary>
    public int W;

    /// <summary>
    /// Creates a new Vector4Int32 using the specified values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector4Int32(int x = 0, int y = 0, int z = 0, int w = 0)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    /// <summary>
    /// Creates a new Vector4Int32 using the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector4Int32(Vector4Int32 vector4Int32)
    {
        X = vector4Int32.X;
        Y = vector4Int32.Y;
        Z = vector4Int32.Z;
        W = vector4Int32.W;
    }

    /// <summary>
    /// Creates a new Vector4Int32 using the specified value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector4Int32(Vector4 vector4, MidpointRounding rounding)
    {
        X = (int)Math.Round(vector4.X, rounding);
        Y = (int)Math.Round(vector4.Y, rounding);
        Z = (int)Math.Round(vector4.Z, rounding);
        W = (int)Math.Round(vector4.W, rounding);
    }
}