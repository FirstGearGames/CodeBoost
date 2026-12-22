using System;
using CodeBoost.Performance;

namespace CodeBoost.Extensions;

/// <summary>
/// Extension methods for working with <see cref="ArraySegment{T}"/> values.
/// </summary>
public static class ArraySegmentExtensions
{
    /// <summary>
    /// Returns the underlying array of the supplied segment to <see cref="TrackedArrayPool{T0}"/> when it is not null.
    /// </summary>
    /// <param name="arraySegment">Segment whose underlying array is returned to <see cref="TrackedArrayPool{T0}"/>.</param>
    public static void ReturnToTrackedArrayPool(this ArraySegment<byte> arraySegment)
    {
        if (arraySegment.Array is not null)
            TrackedArrayPool<byte>.Return(arraySegment.Array);
    }

    /// <summary>
    /// The former name of <see cref="ReturnToTrackedArrayPool"/>.
    /// </summary>
    /// <param name="arraySegment">Segment whose underlying array is returned to <see cref="TrackedArrayPool{T0}"/>.</param>
    [Obsolete("PoolArrayIntoShared was renamed to ReturnToTrackedArrayPool; use ReturnToTrackedArrayPool instead.")]
    public static void PoolArrayIntoShared(this ArraySegment<byte> arraySegment) => arraySegment.ReturnToTrackedArrayPool();
    
    /// <summary>
    /// Gets a non-allocating enumerator for an ArraySegment.
    /// </summary>
    /// <param name="segment">Value to enumerate.</param>
    /// <typeparam name="T0">Type for the ArraySegment.</typeparam>
    /// <returns>An enumerator which uses the offset and count of the ArraySegment.</returns>
    public static ArraySegmentEnumerator<T0> GetEnumerator<T0>(this ArraySegment<T0> segment) => new(segment);

    /// <summary>
    /// A non-allocating enumerator for ArraySegments.
    /// </summary>
    /// <typeparam name="T0">Type for the ArraySegment.</typeparam>
    public struct ArraySegmentEnumerator<T0>
    {
        /// <summary>
        /// The array of the ArraySegment.
        /// </summary>
        private readonly T0[]? _array;
        /// <summary>
        /// The end of the array according to the ArraySegment.Count and ArraySegment.Offset.
        /// </summary>
        private readonly int _endIndex;
        /// <summary>
        /// The current index being enumerated.
        /// </summary>
        private int _index;

        /// <summary>
        /// Initializes a new instance of the <see cref="ArraySegmentEnumerator{T0}"/> struct that walks the supplied segment.
        /// </summary>
        /// <param name="segment">Segment to enumerate.</param>
        public ArraySegmentEnumerator(ArraySegment<T0> segment)
        {
            _array = segment.Array;

            if (_array is null)
            {
                _index = -1;
                _endIndex = -1;

                return;
            }

            _index = segment.Offset - 1;
            _endIndex = segment.Offset + segment.Count;
        }

        /// <summary>
        /// Advances the enumerator to the next entry in the segment.
        /// </summary>
        /// <returns>True when another entry is available; otherwise false.</returns>
        public bool MoveNext()
        {
            _index++;
            return _index < _endIndex;
        }

        /// <summary>
        /// The entry currently being enumerated.
        /// </summary>
        public T0? Current => _array is null ? default : _array[_index];
    }
}