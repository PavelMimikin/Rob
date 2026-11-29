using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ArrayShapeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public ArrayShapeEncoder(BlobBuilder builder)
	{
	}

	public void Shape(int rank, ImmutableArray<int> sizes, ImmutableArray<int> lowerBounds)
	{
	}
}
