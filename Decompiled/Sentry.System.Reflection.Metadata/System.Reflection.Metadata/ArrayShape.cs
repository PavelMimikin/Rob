using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct ArrayShape
{
	public int Rank { get; } = 0;

	public ImmutableArray<int> Sizes { get; } = default;

	public ImmutableArray<int> LowerBounds { get; } = default;

	public ArrayShape(int rank, ImmutableArray<int> sizes, ImmutableArray<int> lowerBounds)
	{
	}
}
