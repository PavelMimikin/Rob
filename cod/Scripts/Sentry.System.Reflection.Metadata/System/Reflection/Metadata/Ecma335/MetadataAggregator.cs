using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MetadataAggregator
	{
		[NullableContext(0)]
		internal struct RowCounts : IComparable<RowCounts>
		{
			public int AggregateInserts;

			public int Updates;

			public int CompareTo(RowCounts other)
			{
				return 0;
			}

			[NullableContext(1)]
			public override string ToString()
			{
				return null;
			}
		}

		private readonly System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<int>> _heapSizes;

		private readonly System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<RowCounts>> _rowCounts;

		public MetadataAggregator(System.Reflection.Metadata.MetadataReader baseReader, IReadOnlyList<System.Reflection.Metadata.MetadataReader> deltaReaders)
		{
		}

		[NullableContext(2)]
		public MetadataAggregator(IReadOnlyList<int> baseTableRowCounts, IReadOnlyList<int> baseHeapSizes, [Nullable(new byte[] { 2, 1 })] IReadOnlyList<System.Reflection.Metadata.MetadataReader> deltaReaders)
		{
		}

		private MetadataAggregator(System.Reflection.Metadata.MetadataReader baseReader, IReadOnlyList<int> baseTableRowCounts, IReadOnlyList<int> baseHeapSizes, IReadOnlyList<System.Reflection.Metadata.MetadataReader> deltaReaders)
		{
		}

		internal MetadataAggregator(RowCounts[][] rowCounts, int[][] heapSizes)
		{
		}

		private static void CalculateBaseCounts(System.Reflection.Metadata.MetadataReader baseReader, out IReadOnlyList<int> baseTableRowCounts, out IReadOnlyList<int> baseHeapSizes)
		{
			baseTableRowCounts = null;
			baseHeapSizes = null;
		}

		private static System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<int>> CalculateHeapSizes(IReadOnlyList<int> baseSizes, IReadOnlyList<System.Reflection.Metadata.MetadataReader> deltaReaders)
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<int>>);
		}

		private static System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<RowCounts>> CalculateRowCounts(IReadOnlyList<int> baseRowCounts, IReadOnlyList<System.Reflection.Metadata.MetadataReader> deltaReaders)
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<RowCounts>>);
		}

		private static System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<T>> ToImmutable<T>(T[][] array)
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Collections.Immutable.ImmutableArray<T>>);
		}

		internal static RowCounts[][] GetBaseRowCounts(IReadOnlyList<int> baseRowCounts, int generations)
		{
			return null;
		}

		internal static void CalculateDeltaRowCountsForGeneration(RowCounts[][] rowCounts, int generation, ref EnCMapTableReader encMapTable)
		{
		}

		public System.Reflection.Metadata.Handle GetGenerationHandle(System.Reflection.Metadata.Handle handle, out int generation)
		{
			generation = default(int);
			return default(System.Reflection.Metadata.Handle);
		}
	}
}
