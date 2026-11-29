namespace System.Text.Json.Serialization.Metadata;

internal readonly struct JsonDerivedType
{
	public Type DerivedType { get; } = null;

	public object? TypeDiscriminator { get; } = null;

	public JsonDerivedType(Type derivedType)
	{
	}

	public JsonDerivedType(Type derivedType, int typeDiscriminator)
	{
	}

	public JsonDerivedType(Type derivedType, string typeDiscriminator)
	{
	}

	internal JsonDerivedType(Type derivedType, object typeDiscriminator)
	{
	}

	internal void Deconstruct(out Type derivedType, out object typeDiscriminator)
	{
		derivedType = null;
		typeDiscriminator = null;
	}
}
