using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	internal interface ISimpleTypeProvider<TType>
	{
		TType GetPrimitiveType(PrimitiveTypeCode typeCode);

		TType GetTypeFromDefinition(System.Reflection.Metadata.MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind);

		TType GetTypeFromReference(System.Reflection.Metadata.MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind);
	}
}
