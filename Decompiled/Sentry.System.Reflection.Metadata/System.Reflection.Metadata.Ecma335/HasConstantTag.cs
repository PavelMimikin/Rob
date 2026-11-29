using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class HasConstantTag
{
	internal const int NumberOfBits = 2;

	internal const int LargeRowSize = 16384;

	internal const uint Field = 0u;

	internal const uint Param = 1u;

	internal const uint Property = 2u;

	internal const uint TagMask = 3u;

	internal const TableMask TablesReferenced = TableMask.Field | TableMask.Param | TableMask.Property;

	internal const uint TagToTokenTypeByteVector = 1509380u;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static EntityHandle ConvertToHandle(uint hasConstant)
	{
		return default;
	}

	internal static uint ConvertToTag(EntityHandle token)
	{
		return 0u;
	}
}
