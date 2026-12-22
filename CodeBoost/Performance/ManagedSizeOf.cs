using System;

namespace CodeBoost.Performance;

/// <summary>
/// The former name of <see cref="MarshalSizeOf{T0}"/>.
/// </summary>
/// <typeparam name="T0">The type to measure.</typeparam>
[Obsolete("ManagedSizeOf was renamed to MarshalSizeOf; use MarshalSizeOf<T0>.Bytes instead.")]
public static class ManagedSizeOf<T0> where T0 : struct
{
    /// <summary>
    /// The former name of <see cref="MarshalSizeOf{T0}.Bytes"/>.
    /// </summary>
    // ReSharper disable once StaticMemberInGenericType
    public static int Value => MarshalSizeOf<T0>.Bytes;
}
