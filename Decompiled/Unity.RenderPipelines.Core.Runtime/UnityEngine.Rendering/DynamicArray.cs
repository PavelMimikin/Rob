using System;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[DebuggerDisplay("Size = {size} Capacity = {capacity}")]
public class DynamicArray<T> where T : new()
{
	public struct Iterator(DynamicArray<T> setOwner)
	{
		private readonly DynamicArray<T> owner = null;

		private int index = 0;

		public ref T Current
		{
			get
			{
				throw null;
			}
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public struct RangeEnumerable
	{
		public struct RangeIterator(DynamicArray<T> setOwner, int first, int numItems)
		{
			private readonly DynamicArray<T> owner = null;

			private int index = 0;

			private int first = 0;

			private int last = 0;

			public ref T Current
			{
				get
				{
					throw null;
				}
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		public RangeIterator iterator;

		public RangeIterator GetEnumerator()
		{
			return default;
		}
	}

	public delegate int SortComparer(T x, T y);

	protected T[] m_Array;

	public int size { get; protected set; }

	public int capacity => 0;

	public ref T this[int index]
	{
		get
		{
			throw null;
		}
	}

	public DynamicArray()
	{
	}

	public DynamicArray(int size)
	{
	}

	public DynamicArray(int capacity, bool resize)
	{
	}

	public DynamicArray(DynamicArray<T> deepCopy)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public int Add(in T value)
	{
		return 0;
	}

	public void AddRange(DynamicArray<T> array)
	{
	}

	public void Insert(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	public void RemoveRange(int index, int count)
	{
	}

	public int FindIndex(int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public int FindIndex(Predicate<T> match)
	{
		return 0;
	}

	public int IndexOf(T item, int index, int count)
	{
		return 0;
	}

	public int IndexOf(T item, int index)
	{
		return 0;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Resize(int newSize, bool keepContent = false)
	{
	}

	public void ResizeAndClear(int newSize)
	{
	}

	public void Reserve(int newCapacity, bool keepContent = false)
	{
	}

	[Obsolete("This is deprecated because it returns an incorrect value. It may returns an array with elements beyond the size. Please use Span/ReadOnly if you want safe raw access to the DynamicArray memory. #from(2023.2)")]
	public static implicit operator T[](DynamicArray<T> array)
	{
		return null;
	}

	public static implicit operator ReadOnlySpan<T>(DynamicArray<T> array)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static implicit operator Span<T>(DynamicArray<T> array)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public Iterator GetEnumerator()
	{
		return default;
	}

	public RangeEnumerable SubRange(int first, int numItems)
	{
		return default;
	}

	protected internal void BumpVersion()
	{
	}
}
