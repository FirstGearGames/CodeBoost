using System;

namespace CodeBoost.Performance;

/// <summary>
/// The former name of <see cref="ReferenceCheck{T0}"/>.
/// </summary>
[Obsolete("ContainsReferences was renamed to ReferenceCheck; use ReferenceCheck instead.")]
public static class ContainsReferences<T0>
{
    /// <summary>
    /// The former name of <see cref="ReferenceCheck{T0}.IsReferenceOrContainsReferences"/>.
    /// </summary>
    [Obsolete("Value was renamed to ReferenceCheck.IsReferenceOrContainsReferences; use ReferenceCheck.IsReferenceOrContainsReferences instead.")]
    // ReSharper disable once StaticMemberInGenericType
    public static readonly bool Value = ReferenceCheck<T0>.IsReferenceOrContainsReferences;
}
