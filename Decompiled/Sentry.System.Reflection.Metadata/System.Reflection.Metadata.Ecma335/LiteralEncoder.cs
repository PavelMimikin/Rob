namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LiteralEncoder
{
	public BlobBuilder Builder { get; } = null;

	public LiteralEncoder(BlobBuilder builder)
	{
	}

	public VectorEncoder Vector()
	{
		return default;
	}

	public void TaggedVector(out CustomAttributeArrayTypeEncoder arrayType, out VectorEncoder vector)
	{
		arrayType = default;
		vector = default;
	}

	public void TaggedVector(Action<CustomAttributeArrayTypeEncoder> arrayType, Action<VectorEncoder> vector)
	{
	}

	public ScalarEncoder Scalar()
	{
		return default;
	}

	public void TaggedScalar(out CustomAttributeElementTypeEncoder type, out ScalarEncoder scalar)
	{
		type = default;
		scalar = default;
	}

	public void TaggedScalar(Action<CustomAttributeElementTypeEncoder> type, Action<ScalarEncoder> scalar)
	{
	}
}
