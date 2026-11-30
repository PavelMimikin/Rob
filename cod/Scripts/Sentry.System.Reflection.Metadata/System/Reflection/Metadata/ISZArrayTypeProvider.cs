using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	internal interface ISZArrayTypeProvider<TType>
	{
		TType GetSZArrayType(TType elementType);
	}
}
