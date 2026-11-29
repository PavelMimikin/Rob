using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class MetadataAggregator
{
	internal struct RowCounts : IComparable<RowCounts>
	{
		public int AggregateInserts;

		public int Updates;

		public int CompareTo(RowCounts other)
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}
	}

	private readonly ImmutableArray<ImmutableArray<int>> _heapSizes;

	private readonly ImmutableArray<ImmutableArray<RowCounts>> _rowCounts;

	public MetadataAggregator(MetadataReader baseReader, IReadOnlyList<MetadataReader> deltaReaders)
	{
	}

	public MetadataAggregator(IReadOnlyList<int>? baseTableRowCounts, IReadOnlyList<int>? baseHeapSizes, IReadOnlyList<MetadataReader>? deltaReaders)
	{
	}

	private MetadataAggregator(MetadataReader baseReader, IReadOnlyList<int> baseTableRowCounts, IReadOnlyList<int> baseHeapSizes, IReadOnlyList<MetadataReader> deltaReaders)
	{
	}

	internal MetadataAggregator(RowCounts[][] rowCounts, int[][] heapSizes)
	{
	}

	private static void CalculateBaseCounts(MetadataReader baseReader, out IReadOnlyList<int> baseTableRowCounts, out IReadOnlyList<int> baseHeapSizes)
	{
		baseTableRowCounts = null;
		baseHeapSizes = null;
	}

	private static ImmutableArray<ImmutableArray<int>> CalculateHeapSizes(IReadOnlyList<int> baseSizes, IReadOnlyList<MetadataReader> deltaReaders)
	{
		return default;
	}

	private static ImmutableArray<ImmutableArray<RowCounts>> CalculateRowCounts(IReadOnlyList<int> baseRowCounts, IReadOnlyList<MetadataReader> deltaReaders)
	{
		return default;
	}

	private static ImmutableArray<ImmutableArray<T>> ToImmutable<T>(T[][] array) where T : notnull
	{
		return default;
	}

	internal static RowCounts[][] GetBaseRowCounts(IReadOnlyList<int> baseRowCounts, int generations)
	{
		return null;
	}

	internal static void CalculateDeltaRowCountsForGeneration(RowCounts[][] rowCounts, int generation, ref EnCMapTableReader encMapTable)
	{
	}

	public Handle GetGenerationHandle(Handle handle, out int generation)
	{
		generation = default;
		return default;
	}
}
