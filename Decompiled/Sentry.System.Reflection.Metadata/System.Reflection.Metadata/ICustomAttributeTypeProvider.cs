namespace System.Reflection.Metadata;

internal interface ICustomAttributeTypeProvider<TType> : ISimpleTypeProvider<TType>, ISZArrayTypeProvider<TType> where TType : notnull
{
	TType GetSystemType();

	bool IsSystemType(TType type);

	TType GetTypeFromSerializedName(string name);

	PrimitiveTypeCode GetUnderlyingEnumType(TType type);
}
