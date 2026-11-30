using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	internal interface ISignatureTypeProvider<TType, TGenericContext> : ISimpleTypeProvider<TType>, IConstructedTypeProvider<TType>, ISZArrayTypeProvider<TType>
	{
		TType GetFunctionPointerType([Nullable(new byte[] { 0, 1 })] MethodSignature<TType> signature);

		TType GetGenericMethodParameter(TGenericContext genericContext, int index);

		TType GetGenericTypeParameter(TGenericContext genericContext, int index);

		TType GetModifiedType(TType modifier, TType unmodifiedType, bool isRequired);

		TType GetPinnedType(TType elementType);

		TType GetTypeFromSpecification(System.Reflection.Metadata.MetadataReader reader, TGenericContext genericContext, TypeSpecificationHandle handle, byte rawTypeKind);
	}
}
