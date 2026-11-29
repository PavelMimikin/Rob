namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
internal class JsonDerivedTypeAttribute : JsonAttribute
{
	public Type DerivedType { get; }

	public object? TypeDiscriminator { get; }

	public JsonDerivedTypeAttribute(Type derivedType)
	{
	}

	public JsonDerivedTypeAttribute(Type derivedType, string typeDiscriminator)
	{
	}

	public JsonDerivedTypeAttribute(Type derivedType, int typeDiscriminator)
	{
	}
}
