namespace System.Text.Json.Serialization.Metadata;

public readonly struct JsonDerivedType
{
	public Type DerivedType { get; } = null;

	public object? TypeDiscriminator { get; } = null;

	internal JsonDerivedType(Type derivedType, object typeDiscriminator)
	{
	}

	internal void Deconstruct(out Type derivedType, out object typeDiscriminator)
	{
		derivedType = null;
		typeDiscriminator = null;
	}
}
