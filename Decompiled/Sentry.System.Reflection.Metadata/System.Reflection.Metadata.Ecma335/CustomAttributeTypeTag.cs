using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class CustomAttributeTypeTag
{
	internal const int NumberOfBits = 3;

	internal const int LargeRowSize = 8192;

	internal const uint MethodDef = 2u;

	internal const uint MemberRef = 3u;

	internal const uint TagMask = 7u;

	internal const ulong TagToTokenTypeByteVector = 168165376uL;

	internal const TableMask TablesReferenced = TableMask.MethodDef | TableMask.MemberRef;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static EntityHandle ConvertToHandle(uint customAttributeType)
	{
		return default;
	}
}
