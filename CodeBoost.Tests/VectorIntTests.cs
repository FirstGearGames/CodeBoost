using System;
using System.Numerics;
using CodeBoost.Types;
using Xunit;

namespace CodeBoost.Tests;

public class VectorIntTests
{
    // ── Vector2Int32 ───────────────────────────────────────────────────────

    [Fact]
    public void Vector2Int32_Default_IsZero()
    {
        Vector2Int32 vector2Int32 = new();

        Assert.Equal(0, vector2Int32.X);
        Assert.Equal(0, vector2Int32.Y);
    }

    [Fact]
    public void Vector2Int32_ExplicitComponents_StoresValues()
    {
        Vector2Int32 vector2Int32 = new(7, -3);

        Assert.Equal(7, vector2Int32.X);
        Assert.Equal(-3, vector2Int32.Y);
    }

    [Fact]
    public void Vector2Int32_CopyConstructor_CopiesComponents()
    {
        Vector2Int32 source = new(2, 4);

        Vector2Int32 copy = new(source);

        Assert.Equal(source.X, copy.X);
        Assert.Equal(source.Y, copy.Y);
    }

    [Theory]
    [InlineData(1.4f, 2.6f, 1, 3)]
    [InlineData(-1.6f, 5.4f, -2, 5)]
    public void Vector2Int32_Vector2Constructor_RoundsComponents(float x, float y, int expectedX, int expectedY)
    {
        Vector2Int32 vector2Int32 = new(new Vector2(x, y), MidpointRounding.AwayFromZero);

        Assert.Equal(expectedX, vector2Int32.X);
        Assert.Equal(expectedY, vector2Int32.Y);
    }

    // ── Vector3Int32 ─────────────────────────────────────────────────────

    [Fact]
    public void Vector3Int32_Default_IsZero()
    {
        Vector3Int32 vector3Int32 = new();

        Assert.Equal(0, vector3Int32.X);
        Assert.Equal(0, vector3Int32.Y);
        Assert.Equal(0, vector3Int32.Z);
    }

    [Fact]
    public void Vector3Int32_ExplicitComponents_StoresValues()
    {
        Vector3Int32 vector3Int32 = new(1, 2, 3);

        Assert.Equal(1, vector3Int32.X);
        Assert.Equal(2, vector3Int32.Y);
        Assert.Equal(3, vector3Int32.Z);
    }

    [Fact]
    public void Vector3Int32_CopyConstructor_CopiesComponents()
    {
        Vector3Int32 source = new(5, 6, 7);

        Vector3Int32 copy = new(source);

        Assert.Equal(source.X, copy.X);
        Assert.Equal(source.Y, copy.Y);
        Assert.Equal(source.Z, copy.Z);
    }

    [Fact]
    public void Vector3Int32_Vector3Constructor_RoundsComponents()
    {
        Vector3Int32 vector3Int32 = new(new Vector3(1.6f, -1.4f, 2.6f), 1f);

        Assert.Equal(2, vector3Int32.X);
        Assert.Equal(-1, vector3Int32.Y);
        Assert.Equal(3, vector3Int32.Z);
    }

    // ── Vector4Int32 ───────────────────────────────────────────────────────

    [Fact]
    public void Vector4Int32_Default_IsZero()
    {
        Vector4Int32 vector4Int32 = new();

        Assert.Equal(0, vector4Int32.X);
        Assert.Equal(0, vector4Int32.Y);
        Assert.Equal(0, vector4Int32.Z);
        Assert.Equal(0, vector4Int32.W);
    }

    [Fact]
    public void Vector4Int32_ExplicitComponents_StoresValues()
    {
        Vector4Int32 vector4Int32 = new(1, 2, 3, 4);

        Assert.Equal(1, vector4Int32.X);
        Assert.Equal(2, vector4Int32.Y);
        Assert.Equal(3, vector4Int32.Z);
        Assert.Equal(4, vector4Int32.W);
    }

    [Fact]
    public void Vector4Int32_CopyConstructor_CopiesComponents()
    {
        Vector4Int32 source = new(1, 2, 3, 4);

        Vector4Int32 copy = new(source);

        Assert.Equal(source.X, copy.X);
        Assert.Equal(source.Y, copy.Y);
        Assert.Equal(source.Z, copy.Z);
        Assert.Equal(source.W, copy.W);
    }

    [Fact]
    public void Vector4Int32_Vector4Constructor_RoundsComponents()
    {
        Vector4Int32 vector4Int32 = new(new Vector4(1.6f, -1.4f, 2.5f, -3.5f), MidpointRounding.AwayFromZero);

        Assert.Equal(2, vector4Int32.X);
        Assert.Equal(-1, vector4Int32.Y);
        Assert.Equal(3, vector4Int32.Z);
        Assert.Equal(-4, vector4Int32.W);
    }
}
