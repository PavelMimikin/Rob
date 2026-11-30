using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace CommunityToolkit.HighPerformance.Buffers
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class StringPool
	{
		[Nullable(0)]
		private struct FixedSizePriorityMap
		{
			[NullableContext(0)]
			private struct MapEntry
			{
				public int HashCode;

				[Nullable(2)]
				public string Value;

				public int NextIndex;

				public int HeapIndex;
			}

			[NullableContext(0)]
			private struct HeapEntry
			{
				public uint Timestamp;

				public int MapIndex;
			}

			private const int EndOfList = -1;

			private readonly int[] buckets;

			private readonly MapEntry[] mapEntries;

			private readonly HeapEntry[] heapEntries;

			private int count;

			private uint timestamp;

			public object SyncRoot
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					return null;
				}
			}

			public FixedSizePriorityMap(int capacity)
			{
				buckets = null;
				mapEntries = null;
				heapEntries = null;
				count = 0;
				timestamp = 0u;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Add(string value, int hashcode)
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public string GetOrAdd(string value, int hashcode)
			{
				return null;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[NullableContext(0)]
			public string GetOrAdd(ReadOnlySpan<char> span, int hashcode)
			{
				return null;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[NullableContext(0)]
			public bool TryGet(ReadOnlySpan<char> span, int hashcode, [Nullable(2)][NotNullWhen(true)] out string value)
			{
				value = null;
				return false;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Reset()
			{
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			[NullableContext(0)]
			private ref string TryGet(ReadOnlySpan<char> span, int hashcode)
			{
				throw null;
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			private void Insert(string value, int hashcode)
			{
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			private void Remove(int hashcode, int mapIndex)
			{
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			private void UpdateTimestamp(ref int heapIndex)
			{
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			[IsReadOnly]
			private void UpdateAllTimestamps()
			{
			}
		}

		private const int DefaultSize = 2048;

		private const int MinimumSize = 32;

		private readonly FixedSizePriorityMap[] maps;

		private readonly int numberOfMaps;

		[CompilerGenerated]
		private static readonly StringPool _003CShared_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSize_003Ek__BackingField;

		public static StringPool Shared
		{
			[CompilerGenerated]
			get
			{
				return _003CShared_003Ek__BackingField;
			}
		}

		public int Size
		{
			[CompilerGenerated]
			get
			{
				return _003CSize_003Ek__BackingField;
			}
		}

		public StringPool()
		{
		}

		public StringPool(int minimumSize)
		{
		}

		public void Add(string value)
		{
		}

		public string GetOrAdd(string value)
		{
			return null;
		}

		[NullableContext(0)]
		public string GetOrAdd(ReadOnlySpan<char> span)
		{
			return null;
		}

		public string GetOrAdd([Nullable(0)] ReadOnlySpan<byte> span, Encoding encoding)
		{
			return null;
		}

		[NullableContext(0)]
		public bool TryGet(ReadOnlySpan<char> span, [Nullable(2)][NotNullWhen(true)] out string value)
		{
			value = null;
			return false;
		}

		public void Reset()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		private static int GetHashCode(ReadOnlySpan<char> span)
		{
			return 0;
		}

		private static void ThrowArgumentOutOfRangeException()
		{
		}
	}
}
