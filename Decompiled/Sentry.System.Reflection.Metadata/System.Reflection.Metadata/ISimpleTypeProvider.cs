namespace System.Reflection.Metadata;

internal interface ISimpleTypeProvider<TType> where TType : notnull
{
	TType GetPrimitiveType(PrimitiveTypeCode typeCode);

	TType GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind);

	TType GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind);
}
