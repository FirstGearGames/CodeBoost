using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeBoost.Logging;
using CodeBoost.Performance;
#pragma warning disable CS8603 // Possible null reference return.
#pragma warning disable CS8601 // Possible null reference assignment.

namespace CodeBoost.Types;

/// <summary>
/// Writes values to a collection of a set size, overwriting old values as needed.
/// </summary>
public class RingBuffer<T0> : IEnumerable<T0>
{
    /// <summary>
    /// A custom enumerator used to prevent garbage collection.
    /// </summary>
    public struct Enumerator : IEnumerator<T0>
    {
        /// <summary>
        /// The current entry in the enumerator.
        /// </summary>
        public T0 Current { get; private set; }

        /// <summary>
        /// The rolling collection to use.
        /// </summary>
        private RingBuffer<T0> _enumeratedRingBuffer;
        /// <summary>
        /// The collection to iterate.
        /// </summary>
        private T0[] _items;
        /// <summary>
        /// The number of entries read during the enumeration.
        /// </summary>
        private int _entriesEnumerated;
        /// <summary>
        /// The start index of enumerations.
        /// </summary>
        private int _startIndex;
        /// <summary>
        /// The capacity of the enumerated collection, captured during initialization.
        /// </summary>
        private int _capacity;
        /// <summary>
        /// True if currently enumerating.
        /// </summary>
        private bool IsEnumerating => _enumeratedRingBuffer is not null;
        /// <summary>
        /// The count of the collection during initialization.
        /// </summary>
        private int _initializeCollectionCount;

        /// <summary>
        /// Captures the current contents of a nonempty buffer for iteration from its oldest entry.
        /// </summary>
        public void Initialize(RingBuffer<T0> ringBuffer)
        {
            // if none are written then return.
            if (ringBuffer.Count == 0)
                return;

            _entriesEnumerated = 0;
            _startIndex = ringBuffer.GetRealIndex(0);
            _enumeratedRingBuffer = ringBuffer;
            _items = ringBuffer.Collection;
            _capacity = ringBuffer.Capacity;
            _initializeCollectionCount = ringBuffer.Count;
            Current = default;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool MoveNext()
        {
            if (!IsEnumerating)
                return false;

            int written = _enumeratedRingBuffer.Count;

            if (written != _initializeCollectionCount)
            {
                Logger<RingBuffer<T0>>.LogError($"Collection was modified during enumeration.");
                Reset();

                return false;
            }

            if (_entriesEnumerated >= written)
            {
                Reset();

                return false;
            }

            int index = _startIndex + _entriesEnumerated;
            if (index >= _capacity)
                index -= _capacity;
            Current = _items[index];

            _entriesEnumerated++;

            return true;
        }

        /// <summary>
        /// Resets the read count.
        /// </summary>
        public void Reset()
        {
            /* Only need to reset value types.
             * Numeric types change during initialization. */
            _enumeratedRingBuffer = default;
            _items = default;
            Current = default;
        }

        object IEnumerator.Current => Current;
        /// <inheritdoc/>
        public void Dispose() { }
    }

    /// <summary>
    /// The current write index of the collection.
    /// </summary>
    public int WriteIndex { get; private set; }
    /// <summary>
    /// The number of entries currently written.
    /// </summary>
    public int Count => _writtenCount;
    /// <summary>
    /// The maximum size of the collection.
    /// </summary>
    public int Capacity;
    /// <summary>
    /// The collection being used.
    /// </summary>
    public T0[] Collection = [];
    /// <summary>
    /// True if initialized.
    /// </summary>
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// The number of entries written. This will never go beyond the capacity but will be less until the capacity is filled.
    /// </summary>
    private int _writtenCount;
    /// <summary>
    /// The enumerator for the collection.
    /// </summary>
    private Enumerator _enumerator;

    /// <summary>
    /// The default capacity when none is specified.
    /// </summary>
    public const int DefaultCapacity = 60;

    /// <summary>
    /// Initializes with default capacity.
    /// </summary>
    public RingBuffer()
    {
        Initialize(DefaultCapacity);
    }

    /// <summary>
    /// Initializes with a set capacity.
    /// </summary>
    /// <param name = "capacity"> Size to initialize the collection as. This cannot be changed after initialized. </param>
    public RingBuffer(int capacity)
    {
        Initialize(capacity);
    }

    /// <summary>
    /// Initializes the collection at length.
    /// </summary>
    /// <param name = "capacity"> Size to initialize the collection as. This cannot be changed after initialized. </param>
    public void Initialize(int capacity)
    {
        if (capacity <= 0)
        {
            Logger<RingBuffer<T0>>.LogError("Collection length must be larger than 0.");
            return;
        }

        if (Collection is null)
        {
            Collection = TrackedArrayPool<T0>.Rent(capacity);
        }
        else if (Collection.Length < capacity)
        {
            TrackedArrayPool<T0>.Return(Collection, Polyfill.IsReferenceOrContainsReferences<T0>());
            Collection = TrackedArrayPool<T0>.Rent(capacity);
        }

        Capacity = capacity;

        Clear();

        IsInitialized = true;
    }

    /// <summary>
    /// Initializes with default capacity.
    /// </summary>
    /// <param name = "log"> True to log automatic initialization. </param>
    public void Initialize()
    {
        if (!IsInitialized)
        {
            Logger<RingBuffer<T0>>.LogInformation($"Instance has been initialized with a default capacity of [{DefaultCapacity}].");
            Initialize(DefaultCapacity);
        }
    }

    /// <summary>
    /// Clears the collection to default values and resets indexing.
    /// </summary>
    public void Clear()
    {
        Array.Clear(Collection, 0, Capacity);

        _writtenCount = 0;
        WriteIndex = 0;
        _enumerator.Reset();
    }

    /// <summary>
    /// Inserts an entry into the collection.
    /// This can be an expensive operation on larger buffers.
    /// </summary>
    /// <param name = "simulatedIndex"> Simulated index to return. A value of 0 would return the first simulated index in the collection. </param>
    /// <param name = "data"> Data to insert. </param>
    public T0 Insert(int simulatedIndex, T0 data)
    {
        int written = _writtenCount;

        // Insert at the end (or into an empty buffer) is an append.
        if (simulatedIndex == written)
            return Add(data);

        int realIndex = GetRealIndex(simulatedIndex);
        if (realIndex == -1)
            return default;

        int capacity = Capacity;
        int lastSimulatedIndex = written == capacity ? written - 1 : written;

        int lRealIndex = capacity - written + lastSimulatedIndex + WriteIndex;
        while (lRealIndex >= capacity)
            lRealIndex -= capacity;

        while (lastSimulatedIndex > simulatedIndex)
        {
            int lPrevRealIndex = lRealIndex - 1;
            if (lPrevRealIndex < 0)
                lPrevRealIndex += capacity;

            Collection[lRealIndex] = Collection[lPrevRealIndex];

            lRealIndex = lPrevRealIndex;
            lastSimulatedIndex--;
        }

        T0 prev = Collection[realIndex];
        Collection[realIndex] = data;
        // If written was not maxed out then increase it.
        if (written < Capacity)
            IncreaseWritten();

        return prev;
    }

    /// <summary>
    /// Adds an entry to the collection, returning a replaced entry.
    /// </summary>
    /// <param name = "data"> Data to add. </param>
    /// <returns> Replaced entry. Value will be default if no entry was replaced. </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T0 Add(T0 data)
    {
        T0 current = Collection[WriteIndex];

        Collection[WriteIndex] = data;
        IncreaseWritten();

        return current;
    }

    /// <summary>
    /// Returns the first entry and removes it from the buffer.
    /// </summary>
    /// <returns> The first entry in the buffer, or the default value if the buffer is empty. </returns>
    public T0 Dequeue()
    {
        if (_writtenCount == 0)
            return default;

        int capacity = Capacity;
        int offset = capacity - _writtenCount + WriteIndex;
        if (offset >= capacity)
            offset -= capacity;

        T0 result = Collection[offset];

        RemoveRange(isFromStart: true, 1);

        return result;
    }

    /// <summary>
    /// Returns whether an entry was dequeued and removes it from the buffer if so.
    /// </summary>
    /// <returns> True if an entry was dequeued; otherwise, false. </returns>
    public bool TryDequeue(out T0 result)
    {
        if (_writtenCount == 0)
        {
            result = default;

            return false;
        }

        int capacity = Capacity;
        int offset = capacity - _writtenCount + WriteIndex;
        if (offset >= capacity)
            offset -= capacity;

        result = Collection[offset];

        RemoveRange(isFromStart: true, 1);

        return true;
    }

    /// <summary>
    /// Adds an entry to the collection, returning a replaced entry.
    /// This method internally redirects to Add.
    /// </summary>
    public T0 Enqueue(T0 data) => Add(data);

    /// <summary>
    /// Returns the value at the actual index as it relates to the simulated index.
    /// </summary>
    /// <param name = "simulatedIndex"> Simulated index to return. A value of 0 would return the first simulated index in the collection. </param>
    /// <returns> The value stored at the simulated index. </returns>
    public T0 this[int simulatedIndex]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            int offset = GetRealIndex(simulatedIndex);
            if (offset < 0)
                return default;

            return Collection[offset];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            int offset = GetRealIndex(simulatedIndex);
            if (offset < 0)
                return;

            Collection[offset] = value;
        }
    }

    /// <summary>
    /// Increases written count and handles offset changes.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void IncreaseWritten()
    {
        int capacity = Capacity;

        int writeIndex = WriteIndex + 1;
        if (writeIndex >= capacity)
            writeIndex = 0;
        WriteIndex = writeIndex;

        if (_writtenCount < capacity)
            _writtenCount++;
    }

    /// <summary>
    /// Outputs the underlying state needed to walk the ring without going through the indexer. Hoisting these in one call avoids repeated property reads when the caller iterates the buffer in a tight loop.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RingBufferWalkState<T0> GetWalkState()
    {
        T0[] collection = Collection;
        int count = _writtenCount;
        int capacity = Capacity;

        int baseReal = capacity - count + WriteIndex;
        if (baseReal >= capacity)
            baseReal -= capacity;

        int lastReal = baseReal + count - 1;
        if (lastReal >= capacity)
            lastReal -= capacity;

        return new(collection, count, capacity, baseReal, lastReal);
    }

    /// <summary>
    /// Returns the real index of the collection using a simulated index.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetRealIndex(int simulatedIndex)
    {
        int written = _writtenCount;
        int capacity = Capacity;

        if ((uint)simulatedIndex >= (uint)written)
        {
            if (Logger<RingBuffer<T0>>.IsErrorEnabled)
                Logger<RingBuffer<T0>>.LogError($"Index [{simulatedIndex}] is out of range. Collection Count [{written}] Capacity [{capacity}].");

            return -1;
        }

        int offset = capacity - written + simulatedIndex + WriteIndex;
        if (offset >= capacity)
            offset -= capacity;

        return offset;
    }

    /// <summary>
    /// Removes values from the simulated start of the collection.
    /// </summary>
    /// <param name = "isFromStart"> True to remove from the start, false to remove from the end. </param>
    /// <param name = "length"> Number of entries to remove. </param>
    public void RemoveRange(bool isFromStart, int length)
    {
        if (length == 0)
            return;

        if (length < 0)
        {
            Logger<RingBuffer<T0>>.LogError("Negative values cannot be removed.");
            return;
        }

        // Full reset if value is at or more than written.
        if (length >= _writtenCount)
        {
            Clear();
            return;
        }

        bool isReferenceOrContainsReferences = Polyfill.IsReferenceOrContainsReferences<T0>();
        int capacity = Capacity;

        if (isFromStart)
        {
            if (isReferenceOrContainsReferences)
            {
                int startReal = capacity - _writtenCount + WriteIndex;
                if (startReal >= capacity)
                    startReal -= capacity;

                ClearCircularRange(startReal, length);
            }

            _writtenCount -= length;
        }
        else
        {
            int newWriteIndex = WriteIndex - length;
            if (newWriteIndex < 0)
                newWriteIndex += capacity;

            if (isReferenceOrContainsReferences)
                ClearCircularRange(newWriteIndex, length);

            _writtenCount -= length;
            WriteIndex = newWriteIndex;
        }
    }

    /// <summary>
    /// Clears a contiguous range of the underlying collection, wrapping around the end when needed.
    /// </summary>
    /// <param name = "startReal"> The real index at which to begin clearing. </param>
    /// <param name = "length"> The number of slots to clear. </param>
    private void ClearCircularRange(int startReal, int length)
    {
        int capacity = Capacity;
        int firstChunk = capacity - startReal;
        if (firstChunk >= length)
        {
            Array.Clear(Collection, startReal, length);
        }
        else
        {
            Array.Clear(Collection, startReal, firstChunk);
            Array.Clear(Collection, 0, length - firstChunk);
        }
    }

    /// <summary>
    /// Returns an enumerator for the collection.
    /// </summary>
    /// <returns> An enumerator for the collection. </returns>
    public Enumerator GetEnumerator()
    {
        _enumerator.Initialize(this);

        return _enumerator;
    }

    IEnumerator<T0> IEnumerable<T0>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}