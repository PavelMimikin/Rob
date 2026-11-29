using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class ImplementationTag
{
	internal const int NumberOfBits = 2;

	internal const int LargeRowSize = 16384;

	internal const uint File = 0u;

	internal const uint AssemblyRef = 1u;

	internal const uint ExportedType = 2u;

	internal const uint TagMask = 3u;

	internal const uint TagToTokenTypeByteVector = 2564902u;

	internal const TableMask TablesReferenced = TableMask.AssemblyRef | TableMask.File | TableMask.ExportedType;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static EntityHandle ConvertToHandle(uint implementation)
	{
		return default;
	}
}
