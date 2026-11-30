using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	internal interface IConstructedTypeProvider<TType> : ISZArrayTypeProvider<TType>
	{
		TType GetGenericInstantiation(TType genericType, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TType> typeArguments);

		TType GetArrayType(TType elementType, ArrayShape shape);

		TType GetByReferenceType(TType elementType);

		TType GetPointerType(TType elementType);
	}
}
