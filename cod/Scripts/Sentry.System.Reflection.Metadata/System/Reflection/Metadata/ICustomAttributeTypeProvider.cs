using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	internal interface ICustomAttributeTypeProvider<TType> : ISimpleTypeProvider<TType>, ISZArrayTypeProvider<TType>
	{
		TType GetSystemType();

		bool IsSystemType(TType type);

		TType GetTypeFromSerializedName(string name);

		PrimitiveTypeCode GetUnderlyingEnumType(TType type);
	}
}
